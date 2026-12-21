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
    /// Mã hóa mật khẩu trong file cấu hình và trong CSDL bằng key ở &lt;thư mục phần mềm&gt;\key\master.key, không phụ thuộc máy.
    /// Dạng lưu: base64 (AES-256-GCM), không có tiền tố: các chỗ lưu mật khẩu mặc định là đã mã hóa.
    /// Bộ cài chép sẵn một master.key; chưa có thì tự sinh, trừ khi file cấu hình đã có mật khẩu mã hóa.
    /// Nội dung master.key là chuỗi bất kỳ từ 16 ký tự, key dùng để mã hóa là SHA-256 của chuỗi đó.
    /// </summary>
    public static class MasterKey
    {
        const int MinLength = 16;
        static readonly Regex Values = new Regex("\"[^\"]*(?:password|passES)[^\"]*\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        static string keyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "key", "master.key");
        public static string KeyPath
        {
            get { return keyPath; }
            set { keyPath = value; }
        }

        /// <summary>
        /// Giá trị không có dạng bản mã. Chỉ dùng cho các mật khẩu không có form nhập (người cài gõ thẳng vào file)
        /// để mã hóa lại ở lần đọc đầu.
        /// </summary>
        public static bool IsPlain(string stored)
        {
            return !string.IsNullOrEmpty(stored) && !LooksEncrypted(stored);
        }

        static bool LooksEncrypted(string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            try { return Convert.FromBase64String(stored).Length > 28; }   // nonce 12 + tag 16 + ít nhất 1 byte
            catch (FormatException) { return false; }
        }

        static System.Collections.Generic.List<string> EncryptedValues(string file)
        {
            var list = new System.Collections.Generic.List<string>();
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return list;
            foreach (Match m in Values.Matches(File.ReadAllText(file, Encoding.UTF8)))
            {
                string v = m.Groups[1].Value.Replace("\\/", "/");
                if (LooksEncrypted(v)) list.Add(v);
            }
            return list;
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
            return SecretCipher.Encrypt(key, plain);
        }

        /// <summary>Bản rõ. Không giải mã được thì gọi <paramref name="log"/> và trả rỗng.</summary>
        public static string Unprotect(string stored, Action<Exception> log)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            try
            {
                byte[] key = Read();
                if (key == null) throw new MasterKeyException("Không có file " + KeyPath);
                string plain;
                if (!SecretCipher.TryDecrypt(key, stored, out plain)) throw new MasterKeyException("master.key không khớp hoặc giá trị đã bị sửa.");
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
                    var values = EncryptedValues(file);
                    if (values.Count == 0) continue;
                    byte[] key = Read();
                    if (key == null) return MissingMessage(file);
                    bool opened = false;
                    string plain;
                    foreach (string v in values)
                        if (SecretCipher.TryDecrypt(key, v, out plain)) { opened = true; break; }
                    if (!opened)
                        return "master.key không đúng với file cấu hình " + Path.GetFileName(file) + "." +
                               "\n\nHãy chép master.key từ máy đã tạo file cấu hình vào thư mục key của phần mềm rồi mở lại." +
                               "\nNếu không còn key cũ, hãy liên hệ bộ phận kỹ thuật.";
                }
                catch (MasterKeyException ex) { return ex.Message; }
                catch (IOException) { return "Không đọc được " + Path.GetFileName(file) + ". File có thể đang bị chương trình khác sử dụng."; }
                catch (UnauthorizedAccessException) { return "Không có quyền đọc " + Path.GetFileName(file) + "."; }
            }
            return null;
        }

        static string MissingMessage(string file)
        {
            return "Thiếu file master.key.\n\nFile cấu hình " + Path.GetFileName(file) + " đã được mã hóa. Hãy chép master.key từ máy đã tạo file đó vào thư mục key của phần mềm rồi mở lại." +
                   "\nNếu không còn key cũ, hãy liên hệ bộ phận kỹ thuật.";
        }

        static bool HasValues(string file)
        {
            return EncryptedValues(file).Count > 0;
        }

        /// <summary>null nếu chưa có file.</summary>
        static byte[] Read()
        {
            if (!File.Exists(KeyPath)) return null;
            string text = File.ReadAllText(KeyPath, Encoding.UTF8).Trim();
            if (text.Length < MinLength)
                throw new MasterKeyException("File master.key rỗng hoặc quá ngắn (cần ít nhất " + MinLength + " ký tự).");
            using (var sha = SHA256.Create()) return sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        }

        static byte[] Create()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(KeyPath));
            string tmp = KeyPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(tmp, NewKeyText());
            try { File.Move(tmp, KeyPath); }   // không đè: tiến trình khác vừa tạo trước thì dùng key của nó
            catch (IOException)
            {
                File.Delete(tmp);
                if (!File.Exists(KeyPath)) throw;
            }
            return Read();
        }

        /// <summary>8 nhóm 4 ký tự in hoa, vd XXXX-XXXX-...; bỏ 0, O, 1, I cho khỏi đọc nhầm (160 bit ngẫu nhiên).</summary>
        static string NewKeyText()
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";   // 32 ký tự: byte % 32 không lệch
            var bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            var text = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                if (i > 0 && i % 4 == 0) text.Append('-');
                text.Append(alphabet[bytes[i] % alphabet.Length]);
            }
            return text.ToString();
        }
    }
}
