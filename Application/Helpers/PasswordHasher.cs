using System.Security.Cryptography;
using System.Text;

namespace DsiTelefonRehberiDDD.Application.Helpers
{
    public static class PasswordHasher
    {
        // Şifreyi SHA-256 ile hash'le
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        // Girilen şifre, hash ile eşleşiyor mu kontrol et
        public static bool Verify(string password, string hashedPassword)
        {
            var computedHash = HashPassword(password);
            return computedHash == hashedPassword;
        }
    }
}
