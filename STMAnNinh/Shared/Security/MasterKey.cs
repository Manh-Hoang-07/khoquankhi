using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace STM.Shared.Security
{
    /// <summary>File kết nối của phần mềm: %ProgramData%\Silver Sea Software\&lt;tên thư mục cài&gt;\connections.json.</summary>
    public static class ConnectionFile
    {
        /// <summary>
        /// Trả đường dẫn file kết nối. Lần đầu (chưa có file, chưa có dấu connections.migrated) thì chép từ file đầu tiên
        /// tìm thấy trong <paramref name="oldFiles"/> (đường dẫn tính từ ProgramData). File cũ giữ nguyên.
        /// Chỉ chép một lần: người dùng xóa file để nhập lại thì không bị chép lại file cũ.
        /// </summary>
        public static string Resolve(string appFolder, params string[] oldFiles)
        {
            return ResolveIn(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), appFolder, oldFiles);
        }

        public static string ResolveIn(string root, string appFolder, params string[] oldFiles)
        {
            string dir = Path.Combine(root, "Silver Sea Software", appFolder);
            string file = Path.Combine(dir, "connections.json");
            string marker = Path.Combine(dir, "connections.migrated");
            try
            {
                if (File.Exists(marker)) return file;
                if (!File.Exists(file))
                {
                    string source = null;
                    foreach (string old in oldFiles)
                        if (File.Exists(Path.Combine(root, old))) { source = Path.Combine(root, old); break; }
                    if (source == null) return file;
                    Directory.CreateDirectory(dir);
                    File.Copy(source, file);
                }
                File.WriteAllText(marker, "");
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return file;
        }
    }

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
            return EncryptedValues(file).Count > 0;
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
