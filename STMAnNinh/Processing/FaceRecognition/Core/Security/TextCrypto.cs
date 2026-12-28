using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace STM_AnNinh.Core.Security
{
    public static class TextCrypto
    {
        #region mã hoá đồng bộ với Nodejs
        public static string Encrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var aes = Aes.Create())
                {
                    aes.BlockSize = 128;
                    aes.KeySize = 256;
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;


                    using var encryptor = aes.CreateEncryptor(key, iv);
                    using var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

    }
}
