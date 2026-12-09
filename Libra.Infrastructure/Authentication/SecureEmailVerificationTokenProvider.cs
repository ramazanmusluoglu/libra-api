using Libra.Application.Abstractions.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Libra.Infrastructure.Authentication
{
    public sealed class SecureEmailVerificationTokenProvider(IOptions<EmailVerificationTokenOptions> options) : IEmailVerificationTokenProvider
    {
        private readonly EmailVerificationTokenOptions _options = options.Value;

        public EmailVerificationTokenResult Create()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

            // Hex karakterleri URL içerisinde güvenle taşınabilir.
            string token = Convert.ToHexString(randomBytes);

            string tokenHash = ComputeHash(token);

            DateTimeOffset expiresAtUtc = DateTimeOffset.UtcNow.AddHours(_options.LifetimeHours);

            return new EmailVerificationTokenResult(
                token,
                tokenHash,
                expiresAtUtc);
        }

        public string ComputeHash(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("E-posta doğrulama tokenı boş olamaz.", nameof(token));
            }

            string normalizedToken = token.Trim().ToUpperInvariant();

            byte[] tokenBytes = Encoding.UTF8.GetBytes(normalizedToken);

            byte[] hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
