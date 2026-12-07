using System;
using System.Security.Cryptography;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Băm mật khẩu PBKDF2-SHA256, định dạng "pbkdf2$sha256$&lt;số lần lặp&gt;$&lt;muối base64&gt;$&lt;băm base64&gt;".
    /// Dùng chung định dạng với các phần mềm STM khác và web (models/user.js). Mật khẩu không bao giờ được lưu/giải mã ngược.
    /// </summary>
    public static class PasswordHasher
    {
        const string Prefix = "pbkdf2$";
        const int Iterations = 210000;
        const int SaltSize = 16;
        const int HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash = Derive(password ?? "", salt, Iterations, HashSize);
            return Prefix + "sha256$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        /// <summary>true nếu chuỗi đã lưu đúng định dạng băm (không phải chuỗi mã hóa cũ).</summary>
        public static bool IsHash(string stored)
        {
            return stored != null && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        /// <summary>So khớp mật khẩu với chuỗi băm đã lưu. Chuỗi không đúng định dạng băm luôn trả false.</summary>
        public static bool Verify(string password, string stored)
        {
            if (!IsHash(stored)) return false;
            string[] p = stored.Split('$');   // pbkdf2, sha256, lặp, muối, băm
            int iterations;
            if (p.Length != 5 || p[1] != "sha256" || !int.TryParse(p[2], out iterations) || iterations <= 0) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(p[3]);
                byte[] expected = Convert.FromBase64String(p[4]);
                if (expected.Length == 0) return false;
                byte[] actual = Derive(password ?? "", salt, iterations, expected.Length);
                return FixedTimeEquals(expected, actual);
            }
            catch (FormatException) { return false; }
        }

        static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(length);
        }

        static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }

    /// <summary>
    /// Mã hóa bí mật lưu trên máy này (mật khẩu "ghi nhớ đăng nhập") bằng DPAPI của Windows:
    /// chỉ tài khoản Windows đã lưu mới giải mã được, chép file cấu hình sang máy/tài khoản khác thì không đọc được.
    /// </summary>
    public static class LocalSecret
    {
        static readonly byte[] entropy = System.Text.Encoding.UTF8.GetBytes("STM.RememberLogin");

        public static string Protect(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            byte[] data = ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(text), entropy, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(data);
        }

        /// <summary>Trả rỗng nếu chưa lưu hoặc không giải mã được (khác máy/tài khoản Windows, dữ liệu hỏng).</summary>
        public static string Unprotect(string stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            try
            {
                return System.Text.Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(stored), entropy, DataProtectionScope.CurrentUser));
            }
            catch (FormatException) { return ""; }
            catch (CryptographicException) { return ""; }
        }
    }
}
