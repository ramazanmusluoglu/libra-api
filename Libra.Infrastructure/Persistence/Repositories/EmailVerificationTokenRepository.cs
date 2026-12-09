using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class EmailVerificationTokenRepository(AppDbContext dbContext) : IEmailVerificationTokenRepository
    {
        public async Task<EmailVerificationToken?>
            GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
        {
            return await dbContext.Set<EmailVerificationToken>().Include(token => token.User).FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);
        }

        public async Task<IReadOnlyList<EmailVerificationToken>>
            GetActiveByUserIdAsync(int userId, DateTimeOffset now, CancellationToken cancellationToken)
        {
            return await dbContext.Set<EmailVerificationToken>().Where(token =>
                    token.UserId == userId &&
                    token.UsedAtUtc == null &&
                    token.RevokedAtUtc == null &&
                    token.ExpiresAtUtc > now).ToListAsync(cancellationToken);
        }

        public void Add(EmailVerificationToken token)
        {
            dbContext.Set<EmailVerificationToken>().Add(token);
        }
    }
}
