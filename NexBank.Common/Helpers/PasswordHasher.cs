using System;
using System.Security.Cryptography;
using NexBank.Common.Constants;

namespace NexBank.Common.Helpers
{
    /// <summary>
    /// Secure password hashing using PBKDF2 (Rfc2898DeriveBytes).
    /// Compatible with .NET Framework 4.8.1.
    /// Never store or log plaintext passwords.
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>
        /// Generates a cryptographically secure random salt.
        /// </summary>
        public static string GenerateSalt()
        {
            var saltBytes = new byte[AppConstants.SaltSizeBytes];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// Hashes a password with the given salt using PBKDF2.
        /// </summary>
        public static string HashPassword(string password, string salt)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));
            if (string.IsNullOrEmpty(salt))
                throw new ArgumentNullException(nameof(salt));

            var saltBytes = Convert.FromBase64String(salt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, AppConstants.Pbkdf2Iterations))
            {
                var hashBytes = pbkdf2.GetBytes(AppConstants.HashSizeBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// Verifies a password against a stored hash and salt.
        /// Uses constant-time comparison to mitigate timing attacks.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(storedSalt))
                return false;

            // Allow placeholder detection during development
            if (storedHash.StartsWith("PLACEHOLDER", StringComparison.OrdinalIgnoreCase))
                return false;

            string computedHash = HashPassword(password, storedSalt);
            return SlowEquals(storedHash, computedHash);
        }

        /// <summary>
        /// Creates both salt and hash for a new password.
        /// </summary>
        public static void CreateHash(string password, out string hash, out string salt)
        {
            salt = GenerateSalt();
            hash = HashPassword(password, salt);
        }

        /// <summary>
        /// Constant-time string comparison to prevent timing attacks.
        /// </summary>
        private static bool SlowEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
