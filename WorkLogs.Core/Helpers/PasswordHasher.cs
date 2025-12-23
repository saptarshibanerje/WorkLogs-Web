using System;
using System.Security.Cryptography;
using System.Text;

namespace WorkLogs.Core.Helpers
{
    public static class PasswordHasher
    {
        // Simple password hasher using SHA256 (for demo purposes)
        // TODO: Replace with BCrypt.Net when network access is available
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public static bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
                return false;

            var hashOfInput = HashPassword(password);
            return string.Equals(hashOfInput, hash, StringComparison.Ordinal);
        }
    }
}
