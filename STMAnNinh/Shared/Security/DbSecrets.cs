using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;

namespace STM.Shared.Security
{
    /// <summary>Máy này chưa có key mã hóa, key không khớp CSDL, hoặc chưa kiểm tra được key. Message hiện được cho người dùng.</summary>
    public class SecretKeyException : Exception
    {
        public SecretKeyException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>
    /// Mã hóa / giải mã các giá trị mật trong CSDL (mật khẩu camera, SMTP, token Zalo, API key).
    /// Key chung cả hệ thống, trên mỗi máy nằm ở mục "dataKey" của file kết nối (mã hóa bằng master.key). tbl_encryption_info giữ
    /// một giá trị kiểm tra: chỉ key giải được giá trị đó mới được dùng, nên máy nhập sai key không ghi được gì.
    /// </summary>
    public static class DbSecrets
    {
        public const string FileProperty = "dataKey";
        const string CheckPlain = "stm-key-check";
        static readonly object gate = new object();
        static byte[] verified;

        /// <summary>Đường dẫn file kết nối của phần mềm; đặt một lần lúc khởi động.</summary>
        public static Func<string> KeyFilePath { get; set; }
        /// <summary>Ghi log khi một giá trị không giải mã được.</summary>
        public static Action<string, Exception> LogError { get; set; }

        public static bool IsProtected(string stored)
        {
            return stored != null && stored.StartsWith(SecretCipher.Prefix, StringComparison.Ordinal);
        }

        /// <summary>Mã hóa để ghi CSDL. Rỗng giữ nguyên rỗng. Ném <see cref="SecretKeyException"/> nếu không có key đúng.</summary>
        public static string Protect(Db db, string plain)
        {
            byte[] key = RequireKey(db);
            return string.IsNullOrEmpty(plain) ? "" : SecretCipher.Encrypt(key, plain);
        }

        /// <summary>
        /// Giải mã giá trị đọc từ CSDL. Ném <see cref="SecretKeyException"/> nếu giá trị chưa được mã hóa hoặc không giải được.
        /// </summary>
        public static string Reveal(Db db, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            if (!IsProtected(stored)) throw new SecretKeyException("Giá trị trong CSDL chưa được mã hóa. Hãy nhập lại giá trị đó trên phần mềm.");
            string plain;
            if (!SecretCipher.TryDecrypt(RequireKey(db), stored, out plain))
                throw new SecretKeyException("Giá trị trong CSDL không giải mã được (không phải dạng mã hóa hoặc đã bị sửa). Hãy nhập lại giá trị đó.");
            return plain;
        }

        /// <summary>Như <see cref="Reveal"/> nhưng không giải được thì ghi log và trả rỗng, để phần mềm vẫn chạy.</summary>
        public static string RevealOrEmpty(Db db, string stored, string what)
        {
            try { return Reveal(db, stored); }
            catch (SecretKeyException ex)
            {
                if (LogError != null) LogError("Không giải mã được " + what, ex);
                return "";
            }
        }

        public static bool HasKey(Db db)
        {
            try { RequireKey(db); return true; }
            catch (SecretKeyException) { return false; }
        }

        public static byte[] RequireKey(Db db)
        {
            lock (gate)
            {
                if (verified != null) return verified;
                byte[] key = ReadLocalKey();
                if (key == null)
                    throw new SecretKeyException("Máy này chưa có key mã hóa. Vào Cấu hình CSDL > Key mã hóa để tạo hoặc nhập key.");
                string check;
                try { check = ReadCheck(db); }
                catch (Exception ex)
                {
                    throw new SecretKeyException("Không kiểm tra được key mã hóa với CSDL: " + ex.Message, ex);
                }
                if (check == null)
                    throw new SecretKeyException("CSDL chưa đăng ký key mã hóa. Vào Cấu hình CSDL > Key mã hóa để tạo key.");
                if (!Matches(key, check))
                    throw new SecretKeyException("Key mã hóa trên máy này không khớp với CSDL. Vào Cấu hình CSDL > Key mã hóa để nhập đúng key.");
                verified = key;
                return key;
            }
        }

        /// <summary>Tạo key mới cho một CSDL chưa có key và lưu vào file của máy này.</summary>
        public static void CreateKey(Db db)
        {
            lock (gate)
            {
                if (ReadCheck(db) != null)
                    throw new SecretKeyException("CSDL này đã có key. Hãy nhập key đã xuất từ máy tạo key.");
                byte[] key = SecretCipher.NewKey();
                // ghi file trước: ghi CSDL trước mà lưu file lỗi thì CSDL bị gắn với một key không ai có
                WriteLocalKey(key);
                db.Execute("insert into tbl_encryption_info (id, key_check) values (0, @c) on conflict (id) do nothing", new { c = SecretCipher.Encrypt(key, CheckPlain) });
                if (!Matches(key, ReadCheck(db)))
                    throw new SecretKeyException("Máy khác vừa tạo key cho CSDL này. Hãy nhập key của máy đó.");
                verified = key;
            }
        }

        /// <summary>Nhập key (base64) từ file đã xuất. Chỉ lưu khi khớp với CSDL.</summary>
        public static void ImportKey(Db db, string text)
        {
            byte[] key;
            try { key = Convert.FromBase64String((text ?? "").Trim()); }
            catch (FormatException) { key = null; }
            if (key == null || key.Length != SecretCipher.KeySize)
                throw new SecretKeyException("Nội dung không phải key mã hóa.");
            lock (gate)
            {
                string check = ReadCheck(db);
                if (check == null) throw new SecretKeyException("CSDL này chưa có key. Hãy tạo key trước.");
                if (!Matches(key, check)) throw new SecretKeyException("Key này không khớp với CSDL đang kết nối.");
                WriteLocalKey(key);
                verified = key;
            }
        }

        /// <summary>Key dạng base64 để cất ngoài hệ thống hoặc đem sang máy khác.</summary>
        public static string ExportKey(Db db)
        {
            return Convert.ToBase64String(RequireKey(db));
        }

        /// <summary>Quên key đã kiểm tra (đổi kết nối CSDL, hoặc trong test).</summary>
        public static void Reset()
        {
            lock (gate) verified = null;
        }

        /// <summary>Giá trị "dataKey" đang có trong file, để các chỗ ghi lại file kết nối không làm mất.</summary>
        public static string ReadStoredKey(string path)
        {
            if (!File.Exists(path)) return null;
            JToken t = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)).GetValue(FileProperty, StringComparison.OrdinalIgnoreCase);
            return t == null || t.Type == JTokenType.Null ? null : (string)t;
        }

        static bool Matches(byte[] key, string check)
        {
            string plain;
            return SecretCipher.TryDecrypt(key, check, out plain) && plain == CheckPlain;
        }

        static string ReadCheck(Db db)
        {
            return db.Scalar<string>("select key_check from tbl_encryption_info where id = 0");
        }

        static byte[] ReadLocalKey()
        {
            string path = KeyFilePath();
            try
            {
                string stored = ReadStoredKey(path);
                if (string.IsNullOrEmpty(stored)) return null;
                Exception error = null;
                string text = MasterKey.Unprotect(stored.StartsWith(MasterKey.Prefix, StringComparison.Ordinal) ? stored : "dpapi:", ex => error = ex);
                if (error != null) throw error;
                return Convert.FromBase64String(text);
            }
            catch (Exception ex)
            {
                throw new SecretKeyException("Không đọc được key mã hóa trong " + path + " (sai master.key, hoặc key lưu theo cách cũ). Hãy nhập lại key.", ex);
            }
        }

        static void WriteLocalKey(byte[] key)
        {
            string path = KeyFilePath();
            if (!File.Exists(path)) throw new SecretKeyException("Chưa có file cấu hình kết nối. Hãy lưu cấu hình kết nối CSDL trước.");
            JObject root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8));
            root[FileProperty] = MasterKey.Protect(Convert.ToBase64String(key), path);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, root.ToString(Formatting.Indented), new UTF8Encoding(false));
            File.Replace(tmp, path, null);
        }
    }
}
