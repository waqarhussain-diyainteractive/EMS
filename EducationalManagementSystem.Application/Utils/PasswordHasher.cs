using System.Security.Cryptography;
using System.Text;

namespace EducationalManagementSystem.Application.Utils
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 32; // 256 bit
        private const int Iterations = 100000; // Increased iterations for more security
        private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;

        /// <summary>
        /// Creates a salted PBKDF2 hash of the password using modern cryptographic standards.
        /// </summary>
        /// <param name="password">The password to hash.</param>
        /// <returns>The hash of the password.</returns>
        public static string Hash(string password)
        {
            // 1. Use modern RandomNumberGenerator for the salt
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // 2. Use the recommended Rfc2898DeriveBytes constructor with the hash algorithm specified
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                _hashAlgorithm,
                KeySize);

            // Combine salt and hash
            var hashBytes = new byte[SaltSize + KeySize];
            Buffer.BlockCopy(salt, 0, hashBytes, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, hashBytes, SaltSize, KeySize);

            return Convert.ToBase64String(hashBytes);
        }

        /// <summary>
        /// Verifies a password against a hash using modern cryptographic standards.
        /// </summary>
        /// <param name="password">The password to check.</param>
        /// <param name="hashedPassword">The hash to check against.</param>
        /// <returns>True if the password is correct, false otherwise.</returns>
        public static bool Verify(string password, string hashedPassword)
        {
            var hashBytes = Convert.FromBase64String(hashedPassword);

            // Get salt from the combined hash
            var salt = new byte[SaltSize];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, SaltSize);

            // 2. Use the recommended Rfc2898DeriveBytes constructor
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                _hashAlgorithm,
                KeySize);

            // Compare the new hash with the hash stored in the database
            // The comparison must be of the same length to be secure.
            return CryptographicOperations.FixedTimeEquals(hash, hashBytes.AsSpan(SaltSize));
        }
    }
}
