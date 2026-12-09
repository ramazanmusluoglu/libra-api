using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IRefreshSessionRepository
    {
        Task<RefreshSession?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

        void Add(RefreshSession refreshSession);

        Task<bool> IsActiveByAccessTokenJtiAsync(string jti, CancellationToken cancellationToken);

        Task<IReadOnlyList<RefreshSession>> GetActiveByUserIdAsync(int userId, DateTimeOffset now, CancellationToken cancellationToken);
    }
}
