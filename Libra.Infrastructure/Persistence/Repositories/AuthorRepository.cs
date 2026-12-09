using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;
using Libra.Application.Features.Authors.GetAll;
using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libra.Infrastructure.Persistence.Repositories
{
    public sealed class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _dbContext;

        public AuthorRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(Author author)
        {
            _dbContext.Set<Author>().Add(author);
        }

        public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Author>().AnyAsync(author => author.Slug == slug, cancellationToken);
        }

        public async Task<bool> ExistsBySlugExceptIdAsync(string slug, int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Author>().AnyAsync(author => author.Slug == slug && author.Id != id, cancellationToken);
        }

        public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<Author>().FirstOrDefaultAsync(author => author.Id == id, cancellationToken);
        }

        public async Task<PagedResult<GetAuthorListItem>> GetPageAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sort,
            string direction,
            CancellationToken cancellationToken)
        {
            IQueryable<Author> query = _dbContext.Set<Author>().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string searchTerm = search.Trim();

                query = query.Where(author => author.Name.Contains(searchTerm) || author.Slug.Contains(searchTerm));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            bool descending = direction.Equals("desc", StringComparison.OrdinalIgnoreCase);

            query = sort.ToLowerInvariant() switch
            {
                "id" when descending => query.OrderByDescending(author => author.Id),

                "id" => query.OrderBy(author => author.Id),

                "name" when descending => query.OrderByDescending(author => author.Name).ThenByDescending(author => author.Id),

                _ => query.OrderBy(author => author.Name).ThenBy(author => author.Id)
            };

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(author =>
                    new GetAuthorListItem(
                        author.Id,
                        author.Name,
                        author.Surname,
                        author.Slug,
                        author.Biography,
                        author.CreatedAtUtc,
                        author.UpdatedAtUtc)).ToListAsync(cancellationToken);

            return new PagedResult<GetAuthorListItem>(
                items,
                pageNumber,
                pageSize,
                totalCount);
        }

        public void Remove(Author author)
        {
            _dbContext.Set<Author>().Remove(author);
        }
    }
}
