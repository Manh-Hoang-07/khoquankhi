using STM_AnNinh.Core.Security;
using STM_AnNinh.Data.Repository;
using Xunit;

namespace STM.Data.Tests
{
    public class Net10CryptoCompatibilityTests
    {
        [Fact]
        public void VerifiesExistingPbkdf2Sha256Hash()
        {
            const string stored = "pbkdf2$sha256$210000$ABEiM0RVZneImaq7zN3u/w==$V1f7+ioUhx0EL5JeV6zWcEh1oJAtKev38F1YF5Q9XYM=";
            Assert.True(PasswordHasher.Verify("mật khẩu", stored));
            Assert.False(PasswordHasher.Verify("sai", stored));
        }

        [Fact]
        public void AesCbcMatchesNodeCiphertext()
        {
            Assert.Equal("EmodF3tS8Ss9XYPHZQhGmA==", TextCrypto.Encrypt("mật khẩu"));
        }
    }
}
