using Libra.Application.Common.Pagination;
using Libra.Application.Features.Authors.GetAll;
using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IAuthorRepository
    {
        public Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken);

        public Task<PagedResult<GetAuthorListItem>> GetPageAsync(int pageNumber,
            int pageSize,
            string? search,
            string sort,
            string direction,
            CancellationToken cancellationToken);

        void Add(Author author);
        void Remove(Author author);

        Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);
        Task<bool> ExistsBySlugExceptIdAsync(string slug, int id, CancellationToken cancellationToken);

    }
}
