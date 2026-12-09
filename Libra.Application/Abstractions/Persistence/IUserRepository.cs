using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

        Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

        void Add(User user);

        Task<User?> GetById(int id, CancellationToken cancellationToken);
    }
}
