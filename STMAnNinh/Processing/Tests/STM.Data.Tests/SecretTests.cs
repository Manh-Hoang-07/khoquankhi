using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using STM.Shared.Security;
using Xunit;

namespace STM.Data.Tests
{
    public class SecretCipherTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("abc123")]
        [InlineData("mật khẩu có dấu @:/#?")]
        [InlineData("rtsp://admin:p%40ss@192.168.1.10:554/stream1")]
        public void MatchesStandardAesGcm_BothDirections(string plain)
        {
            byte[] key = SecretCipher.NewKey();
            byte[] all = Convert.FromBase64String(SecretCipher.Encrypt(key, plain));
            byte[] nonce = all[..12], tag = all[12..28], cipher = all[28..], output = new byte[cipher.Length];
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(nonce, cipher, tag, output);
            Assert.Equal(plain, Encoding.UTF8.GetString(output));

            byte[] input = Encoding.UTF8.GetBytes(plain), c2 = new byte[input.Length], t2 = new byte[16], n2 = RandomNumberGenerator.GetBytes(12);
            aes.Encrypt(n2, input, c2, t2);
            byte[] joined = new byte[28 + c2.Length];
            n2.CopyTo(joined, 0); t2.CopyTo(joined, 12); c2.CopyTo(joined, 28);
            Assert.True(SecretCipher.TryDecrypt(key, Convert.ToBase64String(joined), out string back));
            Assert.Equal(plain, back);
        }

        [Fact]
        public void RejectsWrongKey_Tampering_AndPlainText()
        {
            byte[] key = SecretCipher.NewKey();
            string enc = SecretCipher.Encrypt(key, "abc123");
            Assert.False(SecretCipher.TryDecrypt(SecretCipher.NewKey(), enc, out _));
            byte[] all = Convert.FromBase64String(enc);
            all[^1] ^= 1;
            Assert.False(SecretCipher.TryDecrypt(key, Convert.ToBase64String(all), out _));
            Assert.False(SecretCipher.TryDecrypt(key, "abc123", out _));
            Assert.False(SecretCipher.TryDecrypt(key, "###", out _));
            Assert.NotEqual(enc, SecretCipher.Encrypt(key, "abc123"));
        }
    }

    // MasterKey.KeyPath là biến tĩnh: mọi test dùng nó để trong một lớp (xUnit chạy tuần tự các test cùng lớp).
    public class MasterKeyTests : IDisposable
    {
        readonly string dir = Path.Combine(Path.GetTempPath(), "stm-key-" + Guid.NewGuid().ToString("N"));
        readonly string previousKeyPath = MasterKey.KeyPath;
        string Config => Path.Combine(dir, "connections.json");

        public MasterKeyTests()
        {
            Directory.CreateDirectory(dir);
            MasterKey.KeyPath = Path.Combine(dir, "key", "master.key");
        }

        public void Dispose()
        {
            MasterKey.KeyPath = previousKeyPath;
            Directory.Delete(dir, true);
        }

        void WriteConfig(string password)
        {
            File.WriteAllText(Config, "{\"database\":{\"password\":\"" + password + "\"}}");
        }

        [Fact]
        public void Protect_CreatesKeyOnFirstUse_AndRoundTrips()
        {
            Assert.False(File.Exists(MasterKey.KeyPath));
            string stored = MasterKey.Protect("abc123", Config);
            Assert.True(File.Exists(MasterKey.KeyPath));
            Assert.DoesNotContain("abc123", stored);
            Assert.Equal("abc123", MasterKey.Unprotect(stored, ex => throw ex));
        }

        [Fact]
        public void Protect_DoesNotCreateNewKey_WhenFileAlreadyHasEncryptedValues()
        {
            WriteConfig(MasterKey.Protect("abc123", Config));
            File.Delete(MasterKey.KeyPath);
            Assert.Throws<MasterKeyException>(() => MasterKey.Protect("x", Config));
            Assert.False(File.Exists(MasterKey.KeyPath));
        }

        [Fact]
        public void KeyFileCopiedToAnotherPlace_OpensTheSameValues()
        {
            string stored = DbSecrets.Protect("abc123");
            string copy = Path.Combine(dir, "other.key");
            File.Copy(MasterKey.KeyPath, copy);
            MasterKey.KeyPath = copy;
            Assert.Equal("abc123", DbSecrets.Reveal(stored));
        }

        [Fact]
        public void WrongKey_IsRejected()
        {
            string stored = DbSecrets.Protect("abc123");
            File.WriteAllText(MasterKey.KeyPath, "a-completely-different-key");
            Exception logged = null;
            Assert.Equal("", MasterKey.Unprotect(stored, ex => logged = ex));
            Assert.IsType<MasterKeyException>(logged);
            Assert.Throws<SecretKeyException>(() => DbSecrets.Reveal(stored));
            Assert.Equal("", DbSecrets.RevealOrEmpty(stored, "test"));
        }

        [Fact]
        public void TooShortKey_IsRejected()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(MasterKey.KeyPath));
            File.WriteAllText(MasterKey.KeyPath, "short");
            Assert.Throws<SecretKeyException>(() => DbSecrets.Protect("abc123"));
        }

        [Fact]
        public void EmptyValue_StaysEmpty_WithoutCreatingKey()
        {
            Assert.Equal("", DbSecrets.Protect(""));
            Assert.Equal("", DbSecrets.Reveal(""));
            Assert.False(File.Exists(MasterKey.KeyPath));
        }

        [Fact]
        public void Problem_ReportsMissingAndWrongKey()
        {
            Assert.Null(MasterKey.Problem(Config));   // chưa có file
            WriteConfig("");
            Assert.Null(MasterKey.Problem(Config));   // chưa có giá trị mã hóa

            WriteConfig(MasterKey.Protect("abc123", null));
            Assert.Null(MasterKey.Problem(Config));

            File.WriteAllText(MasterKey.KeyPath, "a-completely-different-key");
            Assert.Contains("không đúng", MasterKey.Problem(Config));

            File.Delete(MasterKey.KeyPath);
            Assert.Contains("Thiếu file master.key", MasterKey.Problem(Config));
        }
    }
}
