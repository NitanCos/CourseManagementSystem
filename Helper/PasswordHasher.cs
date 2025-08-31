using System;
using System.Security.Cryptography;
using System.Text;

namespace CourseManagementSystem.Helpers
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;  // 增加迭代以提升安全

        public static string Hash(string password)
        {
            using var algorithm = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA256);
            var key = Convert.ToBase64String(algorithm.GetBytes(KeySize));
            var salt = Convert.ToBase64String(algorithm.Salt);
            return $"{key}:{salt}";
        }

        public static bool Verify(string password, string hash)
        {
            var parts = hash.Split(':');
            if (parts.Length != 2) return false;

            var key = parts[0];
            var salt = Convert.FromBase64String(parts[1]);

            using var algorithm = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var keyToCheck = Convert.ToBase64String(algorithm.GetBytes(KeySize));
            return keyToCheck == key;
        }
    }
}