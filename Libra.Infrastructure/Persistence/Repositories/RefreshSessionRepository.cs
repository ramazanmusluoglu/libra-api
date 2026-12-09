using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{

    public sealed class RefreshSessionRepository(AppDbContext dbContext) : IRefreshSessionRepository
    {
        public async Task<RefreshSession?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
        {
            return await dbContext.Set<RefreshSession>()
                .Include(session => session.User)
                .FirstOrDefaultAsync(session => session.TokenHash == tokenHash, cancellationToken);
        }

        public void Add(RefreshSession refreshSession)
        {
            dbContext.Set<RefreshSession>().Add(refreshSession);
        }

        public async Task<bool> IsActiveByAccessTokenJtiAsync(string jti, CancellationToken cancellationToken)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;

            return await dbContext.Set<RefreshSession>()
                .AsNoTracking()
                .AnyAsync(
                    session =>
                        session.AccessTokenJti == jti &&
                        session.RevokedAtUtc == null &&
                        session.ExpiresAtUtc > now &&
                        session.User.IsActive,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<RefreshSession>> GetActiveByUserIdAsync(int userId, DateTimeOffset now, CancellationToken cancellationToken)
        {
            return await dbContext.Set<RefreshSession>()
                .Where(session =>
                    session.UserId == userId &&
                    session.RevokedAtUtc == null &&
                    session.ExpiresAtUtc > now)
                .ToListAsync(cancellationToken);
        }
    }
}
