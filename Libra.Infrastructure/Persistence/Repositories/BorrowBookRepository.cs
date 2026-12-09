using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class BorrowBookRepository : IBorrowBookRepository
    {
        private readonly AppDbContext _dbContext;

        public BorrowBookRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Create(BorrowBook borrowBook)
        {
            _dbContext.Set<BorrowBook>().Add(borrowBook);

        }

        public async Task<BorrowBook?> GetActiveLoanByBookIdAsync(int bookId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BorrowBook>()
                .Include(p => p.Book)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.BookId == bookId && p.LoanStatu != Domain.Enums.LoanStatu.Returned, cancellationToken);
        }

        public async Task<IReadOnlyList<BorrowBook>> GetActiveLoansByUserIdAsync(int UserId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BorrowBook>()
                .Include(p => p.Book)
                .Where(p => p.UserId == UserId && p.LoanStatu != Domain.Enums.LoanStatu.Returned)
                .ToListAsync();
        }

        public async Task<BorrowBook?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BorrowBook>().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
    }
}
