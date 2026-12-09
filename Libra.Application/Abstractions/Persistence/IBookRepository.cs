using Libra.Application.Common.Pagination;
using Libra.Application.Features.Books.GetAll;
using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IBookRepository
    {
        public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken);

        public Task<PagedResult<GetBookListItem>> GetPageAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sort,
            string direction,
            CancellationToken cancellationToken);

        void Add(Book book);

        void Remove(Book book);

        Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);
        Task<bool> ExistsBySlugExceptionIdAsync(string slug, int id, CancellationToken cancellationToken);

    }
}
