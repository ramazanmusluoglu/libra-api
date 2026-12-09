namespace Libra.Domain.Entities
{
    public sealed class EmailVerificationToken : Entity<int>, IAuditable
    {
        private EmailVerificationToken()
        {
            // EF Core tarafından kullanılacak.
        }

        public EmailVerificationToken(
      int userId,
      string tokenHash,
      DateTimeOffset expiresAtUtc)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            UserId = userId;

            SetTokenDetails(tokenHash, expiresAtUtc);
        }

        public EmailVerificationToken(
            User user,
            string tokenHash,
            DateTimeOffset expiresAtUtc)
        {
            User = user ??
                throw new ArgumentNullException(nameof(user));

            SetTokenDetails(tokenHash, expiresAtUtc);
        }

        private void SetTokenDetails(
            string tokenHash,
            DateTimeOffset expiresAtUtc)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
            {
                throw new ArgumentException(
                    "Token hash boş olamaz.",
                    nameof(tokenHash));
            }

            if (expiresAtUtc <= DateTimeOffset.UtcNow)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(expiresAtUtc),
                    "Token süresi gelecekte olmalıdır.");
            }

            TokenHash = tokenHash;
            ExpiresAtUtc = expiresAtUtc;
        }

        public int UserId { get; private set; }

        public User User { get; private set; } = null!;

        public string TokenHash { get; private set; } = string.Empty;

        public DateTimeOffset ExpiresAtUtc { get; private set; }

        public DateTimeOffset? UsedAtUtc { get; private set; }

        public DateTimeOffset? RevokedAtUtc { get; private set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }

        public DateTimeOffset? UpdatedAtUtc { get; private set; }

        public bool IsActive(DateTimeOffset now)
        {
            return UsedAtUtc is null &&
                   RevokedAtUtc is null &&
                   ExpiresAtUtc > now;
        }

        public void MarkAsUsed(DateTimeOffset usedAtUtc)
        {
            if (!IsActive(usedAtUtc))
                throw new InvalidOperationException(
                    "E-posta doğrulama tokenı kullanılamaz.");

            UsedAtUtc = usedAtUtc;
        }

        public void Revoke(DateTimeOffset revokedAtUtc)
        {
            if (UsedAtUtc is not null || RevokedAtUtc is not null)
                return;

            RevokedAtUtc = revokedAtUtc;
        }
    }
}

