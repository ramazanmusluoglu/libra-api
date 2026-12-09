using Libra.Application.Abstractions.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Libra.Infrastructure.Authentication
{
    public sealed class SecurePasswordResetTokenProvider(IOptions<PasswordResetTokenOptions> options) : IPasswordResetTokenProvider
    {
        private readonly PasswordResetTokenOptions _options = options.Value;

        public PasswordResetTokenResult Create()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

            string token = Convert.ToHexString(randomBytes);

            string tokenHash = ComputeHash(token);

            DateTimeOffset expiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(_options.LifetimeMinutes);

            return new PasswordResetTokenResult(
                token,
                tokenHash,
                expiresAtUtc);
        }

        public string ComputeHash(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Parola sıfırlama tokenı boş olamaz.", nameof(token));
            }

            string normalizedToken = token.Trim().ToUpperInvariant();

            byte[] tokenBytes = Encoding.UTF8.GetBytes(normalizedToken);

            byte[] hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
