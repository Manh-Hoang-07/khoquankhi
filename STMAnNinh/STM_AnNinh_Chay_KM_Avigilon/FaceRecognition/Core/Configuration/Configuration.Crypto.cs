using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

namespace STM_AnNinh.Core
{
    public partial class Configuration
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



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;


                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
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

        public static string Decrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        #region mã hoá đồng bộ với Nodejs

        private string NodeJSWebDecrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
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
