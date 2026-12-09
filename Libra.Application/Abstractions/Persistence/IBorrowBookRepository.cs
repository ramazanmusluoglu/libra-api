using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IBorrowBookRepository
    {
        void Create(BorrowBook borrowBook);
        public Task<BorrowBook?> GetActiveLoanByBookIdAsync(int bookId, CancellationToken cancellationToken);
        public Task<IReadOnlyList<BorrowBook?>> GetActiveLoansByUserIdAsync(int UserId, CancellationToken cancellationToken);
        public Task<BorrowBook?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
