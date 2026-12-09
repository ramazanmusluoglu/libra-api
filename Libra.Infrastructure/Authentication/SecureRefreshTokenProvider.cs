using Libra.Application.Abstractions.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Libra.Infrastructure.Authentication
{
    public sealed class SecureRefreshTokenProvider(IOptions<RefreshTokenOptions> options) : IRefreshTokenProvider
    {
        private readonly RefreshTokenOptions _options = options.Value;

        public RefreshTokenResult Create()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

            string token = Convert.ToHexString(randomBytes);
            string tokenHash = ComputeHash(token);

            DateTimeOffset expiresAtUtc = DateTimeOffset.UtcNow.AddDays(_options.LifetimeDays);

            return new RefreshTokenResult(token, tokenHash, expiresAtUtc);
        }

        public string ComputeHash(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Refresh token boş olamaz.", nameof(token));

            byte[] tokenBytes = Encoding.UTF8.GetBytes(token);
            byte[] hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
