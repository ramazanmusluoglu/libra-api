using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;
using Libra.Application.Features.BookSubCategories.GetAll;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class BookSubCategoryRepository : IBookSubCategoryRepository
    {
        private readonly AppDbContext _dbContext;

        public BookSubCategoryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(BookSubCategory bookSubCategory)
        {
            _dbContext.Set<BookSubCategory>().Add(bookSubCategory);
        }

        public async Task<bool> AnyByBookMainCategoryIdAsync(int bookMainCategoryId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookSubCategory>().AnyAsync(category => category.BookMainCategoryId == bookMainCategoryId, cancellationToken);
        }

        public async Task<bool> ExistsBySlugAsync(int bookMainCategoryId, string slug, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookSubCategory>()
                .AnyAsync(category => category.BookMainCategoryId == bookMainCategoryId && category.Slug == slug, cancellationToken);
        }

        public async Task<bool> ExistsBySlugExceptIdAsync(int bookMainCategoryId, string slug, int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookSubCategory>()
                .AnyAsync(category => category.BookMainCategoryId == bookMainCategoryId && category.Slug == slug && category.Id != id, cancellationToken);
        }

        public async Task<PagedResult<GetBookSubCategoryListItem>> GetPageAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string sort,
        string direction,
        CancellationToken cancellationToken)
        {
            IQueryable<BookSubCategory> query = _dbContext.Set<BookSubCategory>().AsNoTracking();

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
            new GetBookSubCategoryListItem(
                category.Id,
                category.Name,
                category.Slug,
                category.CreatedAtUtc,
                category.UpdatedAtUtc,
                category.BookMainCategoryId,
                category.BookMainCategory.Name)).ToListAsync(cancellationToken);

            return new PagedResult<GetBookSubCategoryListItem>(
                items,
                pageNumber,
                pageSize,
                totalCount);
        }

        public async Task<BookSubCategory?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<BookSubCategory>().Include(p => p.BookMainCategory).FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
        }

        public void Remove(BookSubCategory bookSubCategory)
        {
            _dbContext.Set<BookSubCategory>().Remove(bookSubCategory);
        }
    }
}
