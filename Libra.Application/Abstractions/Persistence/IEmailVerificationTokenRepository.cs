using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IEmailVerificationTokenRepository
    {
        Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

        Task<IReadOnlyList<EmailVerificationToken>>
            GetActiveByUserIdAsync(
                int userId,
                DateTimeOffset now,
                CancellationToken cancellationToken);

        void Add(EmailVerificationToken token);
    }
}
