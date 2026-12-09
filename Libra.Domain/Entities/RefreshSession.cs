namespace Libra.Domain.Entities
{
    public sealed class RefreshSession : Entity<int>, IAuditable
    {
        private RefreshSession()
        {
            // EF Core tarafından kullanılacak.
        }

        public RefreshSession(
            int userId,
            string tokenHash,
            DateTimeOffset expiresAtUtc,
            string accessTokenJti)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            if (string.IsNullOrWhiteSpace(tokenHash))
                throw new ArgumentException("Token hash boş olamaz.", nameof(tokenHash));

            if (string.IsNullOrWhiteSpace(accessTokenJti))
                throw new ArgumentException("Access token JTI değeri boş olamaz.", nameof(accessTokenJti));

            UserId = userId;
            TokenHash = tokenHash;
            ExpiresAtUtc = expiresAtUtc;
            AccessTokenJti = accessTokenJti;
        }

        public void Revoke(DateTimeOffset revokedAtUtc, int? replacedBySessionId = null, string? reason = null)
        {
            if (RevokedAtUtc is not null)
                throw new InvalidOperationException("Bu refresh oturumu zaten iptal edilmiş.");

            RevokedAtUtc = revokedAtUtc;
            ReplacedBySessionId = replacedBySessionId;
            RevokeReason = reason;
        }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        public string TokenHash { get; private set; } = string.Empty;

        public DateTimeOffset ExpiresAtUtc { get; private set; }
        public DateTimeOffset? RevokedAtUtc { get; private set; }

        public int? ReplacedBySessionId { get; private set; }
        public string? RevokeReason { get; private set; }

        public string? AccessTokenJti { get; private set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
    }
}
