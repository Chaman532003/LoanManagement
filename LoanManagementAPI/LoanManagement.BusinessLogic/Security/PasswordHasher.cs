using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace LoanManagement.BusinessLogic.Security
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            var salt = GenerateSalt();
            var hash = HashPasswordWithSalt(password, salt);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            var parts = hashedPassword.Split(':');
            if (parts.Length != 2) return false;

            var salt = Convert.FromBase64String(parts[0]);
            var hash = Convert.FromBase64String(parts[1]);
            var newHash = HashPasswordWithSalt(password, salt);

            return hash.SequenceEqual(newHash);
        }

        private static byte[] GenerateSalt()
        {
            var salt = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return salt;
        }

        private static byte[] HashPasswordWithSalt(string password, byte[] salt)
        {
            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 8,
                Iterations = 4,
                MemorySize = 1024 * 1024
            };
            return argon2.GetBytes(32);
        }
    }
}