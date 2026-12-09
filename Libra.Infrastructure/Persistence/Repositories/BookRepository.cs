using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;
using Libra.Application.Features.Books.GetAll;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class BookRepository : IBookRepository
    {
        private readonly AppDbContext _dbContext;

        public BookRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(Book book)
        {
            _dbContext.Set<Book>().Add(book);
        }

        public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Book>().AnyAsync(p => p.Slug == slug, cancellationToken);
        }

        public async Task<bool> ExistsBySlugExceptionIdAsync(string slug, int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Book>().AnyAsync(p => p.Slug == slug && p.Id != id, cancellationToken);
        }

        public async Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Book>().Include(p => p.Author).Include(p => p.BookSubCategory).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<PagedResult<GetBookListItem>> GetPageAsync(int pageNumber, int pageSize, string? search, string sort, string direction, CancellationToken cancellationToken)
        {
            IQueryable<Book> query = _dbContext.Set<Book>().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string searchTerm = search.Trim();

                query = query.Where(category => category.Name.Contains(searchTerm) || category.Slug.Contains(searchTerm));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            bool descending = direction.Equals("desc", StringComparison.OrdinalIgnoreCase);

            query = sort.ToLowerInvariant() switch
            {
                "id" when descending => query.OrderByDescending(category => category.Id),

                "id" => query.OrderBy(category => category.Id),

                "name" when descending => query.OrderByDescending(category => category.Name).ThenByDescending(category => category.Id),

                _ => query.OrderBy(category => category.Name).ThenBy(category => category.Id)
            };

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(p =>
                    new GetBookListItem(
                        p.Id,
                        p.Name,
                        p.Slug,
                        p.BookSubCategoryId,
                        p.AuthorId,
                        p.ISBN,
                        p.PageSize,
                        p.BookSubCategory.Name,
                        $"{p.Author.Name} {p.Author.Surname}",
                        p.CreatedAtUtc,
                        p.UpdatedAtUtc)).ToListAsync(cancellationToken);

            return new PagedResult<GetBookListItem>(
                items,
                pageNumber,
                pageSize,
                totalCount);
        }

        public void Remove(Book book)
        {
            _dbContext.Set<Book>().Remove(book);
        }
    }
}
