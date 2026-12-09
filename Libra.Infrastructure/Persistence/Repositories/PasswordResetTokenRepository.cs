using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class PasswordResetTokenRepository(AppDbContext dbContext) : IPasswordResetTokenRepository
    {
        public async Task<PasswordResetToken?>
            GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
        {
            return await dbContext.Set<PasswordResetToken>().Include(token => token.User).FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);
        }

        public async Task<IReadOnlyList<PasswordResetToken>> GetActiveByUserIdAsync(int userId, DateTimeOffset now, CancellationToken cancellationToken)
        {
            return await dbContext.Set<PasswordResetToken>()
                .Where(token => token.UserId == userId &&
                token.UsedAtUtc == null &&
                token.RevokedAtUtc == null &&
                token.ExpiresAtUtc > now).ToListAsync(cancellationToken);
        }

        public void Add(PasswordResetToken token)
        {
            dbContext.Set<PasswordResetToken>().Add(token);
        }
    }
}
