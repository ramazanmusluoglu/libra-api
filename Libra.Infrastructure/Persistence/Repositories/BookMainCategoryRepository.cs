using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;
using Libra.Application.Features.BookMainCategories.GetAll;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class BookMainCategoryRepository : IBookMainCategoryRepository
    {
        private readonly AppDbContext _dbContext;

        public BookMainCategoryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BookMainCategory?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookMainCategory>().FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
        }

        public async Task<PagedResult<GetBookMainCategoryListItem>>
            GetPageAsync(
                int pageNumber,
                int pageSize,
                string? search,
                string sort,
                string direction,
                CancellationToken cancellationToken)
        {
            IQueryable<BookMainCategory> query = _dbContext.Set<BookMainCategory>().AsNoTracking();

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

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(category =>
                    new GetBookMainCategoryListItem(
                        category.Id,
                        category.Name,
                        category.Slug)).ToListAsync(cancellationToken);

            return new PagedResult<GetBookMainCategoryListItem>(
                items,
                pageNumber,
                pageSize,
                totalCount);
        }

        public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookMainCategory>().AnyAsync(category => category.Slug == slug, cancellationToken);
        }

        public async Task<bool> ExistsBySlugExceptIdAsync(string slug, int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookMainCategory>().AnyAsync(category => category.Slug == slug && category.Id != id, cancellationToken);
        }

        public void Add(BookMainCategory bookMainCategory)
        {
            _dbContext.Set<BookMainCategory>().Add(bookMainCategory);
        }

        public void Remove(BookMainCategory bookMainCategory)
        {
            _dbContext.Set<BookMainCategory>().Remove(bookMainCategory);
        }
    }
}
