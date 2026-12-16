using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace STM.Shared.Security
{
    /// <summary>Thiếu master.key, hoặc key không đọc được. Message hiện được cho người dùng.</summary>
    public class MasterKeyException : Exception
    {
        public MasterKeyException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>
    /// Mã hóa mật khẩu trong các file cấu hình bằng key ở &lt;thư mục phần mềm&gt;\key\master.key, không phụ thuộc máy:
    /// chép file cấu hình kèm master.key sang máy khác là đọc được. Dạng lưu: "mk:v1:" + base64 (AES-256-GCM).
    /// Bộ cài chép sẵn một master.key; chưa có thì tự sinh, trừ khi file cấu hình đã có giá trị mã hóa bằng key khác.
    /// Nội dung master.key là chuỗi bất kỳ từ 16 ký tự, key dùng để mã hóa là SHA-256 của chuỗi đó.
    /// </summary>
    public static class MasterKey
    {
        public const string Prefix = "mk:v1:";
        const string OldPrefix = "dpapi:";
        const int MinLength = 16;
        static readonly Regex Values = new Regex(@"mk:v1:[A-Za-z0-9+/=]+", RegexOptions.Compiled);

        static string keyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "key", "master.key");
        public static string KeyPath
        {
            get { return keyPath; }
            set { keyPath = value; }
        }

        /// <summary>Giá trị người dùng gõ tay dạng rõ vào file, cần mã hóa lại.</summary>
        public static bool IsPlain(string stored)
        {
            return !string.IsNullOrEmpty(stored) && !stored.StartsWith(Prefix, StringComparison.Ordinal) && !stored.StartsWith(OldPrefix, StringComparison.Ordinal);
        }

        /// <summary>Mã hóa để ghi vào <paramref name="file"/>. Rỗng giữ nguyên rỗng.</summary>
        public static string Protect(string plain, string file)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            byte[] key = Read();
            if (key == null)
            {
                if (HasValues(file)) throw new MasterKeyException(MissingMessage(file));
                key = Create();
            }
            return Prefix + SecretCipher.Encrypt(key, plain).Substring(SecretCipher.Prefix.Length);
        }

        /// <summary>Bản rõ. Chuỗi gõ tay dạng rõ trả nguyên. Không giải mã được thì gọi <paramref name="log"/> và trả rỗng.</summary>
        public static string Unprotect(string stored, Action<Exception> log)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            if (IsPlain(stored)) return stored;
            try
            {
                if (!stored.StartsWith(Prefix, StringComparison.Ordinal))
                    throw new MasterKeyException("Mật khẩu lưu theo cách cũ (DPAPI), cần nhập lại.");
                byte[] key = Read();
                if (key == null) throw new MasterKeyException("Không có file " + KeyPath);
                string plain;
                if (!TryDecrypt(key, stored, out plain)) throw new MasterKeyException("master.key không khớp hoặc giá trị đã bị sửa.");
                return plain;
            }
            catch (Exception ex)
            {
                if (log != null) log(ex);
                return "";
            }
        }

        /// <summary>
        /// Kiểm tra lúc khởi động. null = chạy được. Khác null = lý do phải dừng: các file đã có giá trị mã hóa
        /// mà thiếu master.key, hoặc master.key không mở được giá trị nào trong một file.
        /// </summary>
        public static string Problem(params string[] files)
        {
            foreach (string file in files)
            {
                try
                {
                    if (!HasValues(file)) continue;
                    byte[] key = Read();
                    if (key == null) return MissingMessage(file);
                    bool opened = false;
                    string plain;
                    foreach (Match m in Values.Matches(File.ReadAllText(file, Encoding.UTF8).Replace("\\/", "/")))
                        if (TryDecrypt(key, m.Value, out plain)) { opened = true; break; }
                    if (!opened)
                        return "master.key không đúng với file cấu hình này.\n\nFile key: " + KeyPath + "\nFile cấu hình: " + file +
                               "\n\nHãy chép master.key từ máy đã tạo file cấu hình vào đúng đường dẫn trên rồi mở lại phần mềm." +
                               "\nNếu không còn key cũ: xóa file cấu hình trên rồi mở lại để nhập lại.";
                }
                catch (MasterKeyException ex) { return ex.Message; }
                catch (IOException ex) { return "Không đọc được " + file + ": " + ex.Message; }
                catch (UnauthorizedAccessException ex) { return "Không đọc được " + file + ": " + ex.Message; }
            }
            return null;
        }

        static string MissingMessage(string file)
        {
            return "Thiếu file master.key.\n\nFile cấu hình " + file + " đã được mã hóa. Hãy chép master.key từ máy đã tạo file đó vào:\n" + KeyPath +
                   "\n\nrồi mở lại phần mềm. Nếu không còn key cũ: xóa file cấu hình trên rồi mở lại để nhập lại.";
        }

        static bool HasValues(string file)
        {
            return !string.IsNullOrEmpty(file) && File.Exists(file) && File.ReadAllText(file, Encoding.UTF8).Contains(Prefix);
        }

        static bool TryDecrypt(byte[] key, string stored, out string plain)
        {
            return SecretCipher.TryDecrypt(key, SecretCipher.Prefix + stored.Substring(Prefix.Length), out plain);
        }

        /// <summary>null nếu chưa có file.</summary>
        static byte[] Read()
        {
            if (!File.Exists(KeyPath)) return null;
            string text = File.ReadAllText(KeyPath, Encoding.UTF8).Trim();
            if (text.Length < MinLength)
                throw new MasterKeyException("File " + KeyPath + " rỗng hoặc quá ngắn (cần ít nhất " + MinLength + " ký tự).");
            using (var sha = SHA256.Create()) return sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        }

        static byte[] Create()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(KeyPath));
            string tmp = KeyPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(tmp, Convert.ToBase64String(SecretCipher.NewKey()));
            try { File.Move(tmp, KeyPath); }   // không đè: tiến trình khác vừa tạo trước thì dùng key của nó
            catch (IOException)
            {
                File.Delete(tmp);
                if (!File.Exists(KeyPath)) throw;
            }
            return Read();
        }
    }
}
