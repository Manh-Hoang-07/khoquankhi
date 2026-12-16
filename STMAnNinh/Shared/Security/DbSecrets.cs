using System;

namespace STM.Shared.Security
{
    /// <summary>Không mã hóa hoặc không giải mã được một giá trị mật trong CSDL. Message hiện được cho người dùng.</summary>
    public class SecretKeyException : Exception
    {
        public SecretKeyException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>
    /// Mã hóa / giải mã các giá trị mật trong CSDL (mật khẩu camera, SMTP, token Zalo, API key) bằng <see cref="MasterKey"/>.
    /// Các phần mềm dùng chung một CSDL phải dùng chung một master.key.
    /// </summary>
    public static class DbSecrets
    {
        /// <summary>Ghi log khi một giá trị không giải mã được.</summary>
        public static Action<string, Exception> LogError { get; set; }

        /// <summary>Mã hóa để ghi CSDL. Rỗng giữ nguyên rỗng.</summary>
        public static string Protect(string plain)
        {
            try { return MasterKey.Protect(plain, null); }
            catch (Exception ex) { throw new SecretKeyException(ex.Message, ex); }
        }

        /// <summary>Giải mã giá trị đọc từ CSDL. Ném <see cref="SecretKeyException"/> nếu không giải được.</summary>
        public static string Reveal(string stored)
        {
            Exception error = null;
            string plain = MasterKey.Unprotect(stored, ex => error = ex);
            if (error != null)
                throw new SecretKeyException("Giá trị trong CSDL không giải mã được (master.key không khớp hoặc giá trị chưa mã hóa). Hãy nhập lại giá trị đó.", error);
            return plain;
        }

        /// <summary>Như <see cref="Reveal"/> nhưng không giải được thì ghi log và trả rỗng, để phần mềm vẫn chạy.</summary>
        public static string RevealOrEmpty(string stored, string what)
        {
            try { return Reveal(stored); }
            catch (SecretKeyException ex)
            {
                if (LogError != null) LogError("Không giải mã được " + what, ex);
                return "";
            }
        }
    }
}
