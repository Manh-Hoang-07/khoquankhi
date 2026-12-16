using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace STM.Shared.Security
{
    /// <summary>
    /// AES-256-GCM cho các giá trị mật lưu trong CSDL. Dạng lưu: "enc:v1:" + base64(nonce 12 byte | tag 16 byte | bản mã).
    /// .NET Framework 4.8 không có lớp AesGcm nên gọi CNG của Windows (bcrypt.dll).
    /// </summary>
    public static class SecretCipher
    {
        public const string Prefix = "enc:v1:";
        public const int KeySize = 32;
        const int NonceSize = 12, TagSize = 16;

        public static byte[] NewKey()
        {
            return Random(KeySize);
        }

        public static string Encrypt(byte[] key, string plain)
        {
            byte[] input = Encoding.UTF8.GetBytes(plain ?? "");
            byte[] nonce = Random(NonceSize), tag = new byte[TagSize], cipher = new byte[input.Length];
            int status = Run(true, key, nonce, tag, input, cipher);
            if (status != 0) throw new CryptographicException("BCryptEncrypt 0x" + status.ToString("X8"));

            byte[] all = new byte[NonceSize + TagSize + cipher.Length];
            Buffer.BlockCopy(nonce, 0, all, 0, NonceSize);
            Buffer.BlockCopy(tag, 0, all, NonceSize, TagSize);
            Buffer.BlockCopy(cipher, 0, all, NonceSize + TagSize, cipher.Length);
            return Prefix + Convert.ToBase64String(all);
        }

        /// <summary>false nếu không phải giá trị đã mã hóa, sai key hoặc dữ liệu bị sửa.</summary>
        public static bool TryDecrypt(byte[] key, string stored, out string plain)
        {
            plain = null;
            if (key == null || stored == null || !stored.StartsWith(Prefix, StringComparison.Ordinal)) return false;
            byte[] all;
            try { all = Convert.FromBase64String(stored.Substring(Prefix.Length)); }
            catch (FormatException) { return false; }
            if (all.Length < NonceSize + TagSize) return false;

            byte[] nonce = new byte[NonceSize], tag = new byte[TagSize], cipher = new byte[all.Length - NonceSize - TagSize];
            Buffer.BlockCopy(all, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(all, NonceSize, tag, 0, TagSize);
            Buffer.BlockCopy(all, NonceSize + TagSize, cipher, 0, cipher.Length);
            byte[] output = new byte[cipher.Length];
            if (Run(false, key, nonce, tag, cipher, output) != 0) return false;
            plain = Encoding.UTF8.GetString(output);
            return true;
        }

        static byte[] Random(int size)
        {
            var b = new byte[size];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(b);
            return b;
        }

        static int Run(bool encrypt, byte[] key, byte[] nonce, byte[] tag, byte[] input, byte[] output)
        {
            if (key == null || key.Length != KeySize) throw new ArgumentException("Key phải dài 32 byte.", "key");
            IntPtr alg = IntPtr.Zero, handle = IntPtr.Zero;
            GCHandle pinNonce = GCHandle.Alloc(nonce, GCHandleType.Pinned), pinTag = GCHandle.Alloc(tag, GCHandleType.Pinned);
            try
            {
                Check(BCryptOpenAlgorithmProvider(out alg, "AES", null, 0));
                byte[] mode = Encoding.Unicode.GetBytes("ChainingModeGCM\0");
                Check(BCryptSetProperty(alg, "ChainingMode", mode, mode.Length, 0));
                Check(BCryptGenerateSymmetricKey(alg, out handle, IntPtr.Zero, 0, key, key.Length, 0));

                var info = new AuthInfo();
                info.cbSize = Marshal.SizeOf(typeof(AuthInfo));
                info.dwInfoVersion = 1;
                info.pbNonce = pinNonce.AddrOfPinnedObject();
                info.cbNonce = nonce.Length;
                info.pbTag = pinTag.AddrOfPinnedObject();
                info.cbTag = tag.Length;

                int written;
                return encrypt
                    ? BCryptEncrypt(handle, input, input.Length, ref info, null, 0, output, output.Length, out written, 0)
                    : BCryptDecrypt(handle, input, input.Length, ref info, null, 0, output, output.Length, out written, 0);
            }
            finally
            {
                if (handle != IntPtr.Zero) BCryptDestroyKey(handle);
                if (alg != IntPtr.Zero) BCryptCloseAlgorithmProvider(alg, 0);
                pinNonce.Free();
                pinTag.Free();
            }
        }

        static void Check(int status)
        {
            if (status != 0) throw new CryptographicException("CNG 0x" + status.ToString("X8"));
        }

        [StructLayout(LayoutKind.Sequential)]
        struct AuthInfo
        {
            public int cbSize, dwInfoVersion;
            public IntPtr pbNonce; public int cbNonce;
            public IntPtr pbAuthData; public int cbAuthData;
            public IntPtr pbTag; public int cbTag;
            public IntPtr pbMacContext; public int cbMacContext;
            public int cbAAD;
            public long cbData;
            public int dwFlags;
        }

        [DllImport("bcrypt.dll", CharSet = CharSet.Unicode)]
        static extern int BCryptOpenAlgorithmProvider(out IntPtr alg, string algId, string implementation, int flags);
        [DllImport("bcrypt.dll")]
        static extern int BCryptCloseAlgorithmProvider(IntPtr alg, int flags);
        [DllImport("bcrypt.dll", CharSet = CharSet.Unicode)]
        static extern int BCryptSetProperty(IntPtr obj, string property, byte[] input, int inputSize, int flags);
        [DllImport("bcrypt.dll")]
        static extern int BCryptGenerateSymmetricKey(IntPtr alg, out IntPtr key, IntPtr keyObject, int keyObjectSize, byte[] secret, int secretSize, int flags);
        [DllImport("bcrypt.dll")]
        static extern int BCryptDestroyKey(IntPtr key);
        [DllImport("bcrypt.dll")]
        static extern int BCryptEncrypt(IntPtr key, byte[] input, int inputSize, ref AuthInfo info, byte[] iv, int ivSize, byte[] output, int outputSize, out int written, int flags);
        [DllImport("bcrypt.dll")]
        static extern int BCryptDecrypt(IntPtr key, byte[] input, int inputSize, ref AuthInfo info, byte[] iv, int ivSize, byte[] output, int outputSize, out int written, int flags);
    }
}
