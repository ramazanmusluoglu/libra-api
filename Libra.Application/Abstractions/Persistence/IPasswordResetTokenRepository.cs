using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IPasswordResetTokenRepository
    {
        Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

        Task<IReadOnlyList<PasswordResetToken>>
            GetActiveByUserIdAsync(
                int userId,
                DateTimeOffset now,
                CancellationToken cancellationToken);

        void Add(PasswordResetToken token);
    }
}
