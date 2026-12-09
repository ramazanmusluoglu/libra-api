using Libra.Application.Common.Pagination;
using Libra.Application.Features.BookMainCategories.GetAll;
using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IBookMainCategoryRepository
    {
        Task<BookMainCategory?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<PagedResult<GetBookMainCategoryListItem>> GetPageAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sort,
            string direction,
            CancellationToken cancellationToken);

        void Add(BookMainCategory bookMainCategory);
        void Remove(BookMainCategory bookMainCategory);
        Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);
        Task<bool> ExistsBySlugExceptIdAsync(string slug, int id, CancellationToken cancellationToken);

    }
}
