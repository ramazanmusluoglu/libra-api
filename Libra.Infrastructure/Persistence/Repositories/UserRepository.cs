using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
        }

        public async Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<User>().AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
        }

        public void Add(User user)
        {
            _dbContext.Set<User>().Add(user);
        }

        public async Task<User?> GetById(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<User>().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
    }
}
