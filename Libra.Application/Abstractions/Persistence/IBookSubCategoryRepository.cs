using Libra.Application.Common.Pagination;
using Libra.Application.Features.BookSubCategories.GetAll;
using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Persistence
{
    public interface IBookSubCategoryRepository
    {
        Task<BookSubCategory?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<PagedResult<GetBookSubCategoryListItem>> GetPageAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sort,
            string direction,
            CancellationToken cancellationToken);

        void Add(BookSubCategory bookSubCategory);
        void Remove(BookSubCategory bookSubCategory);
        Task<bool> ExistsBySlugAsync(int bookMainCategoryId, string slug, CancellationToken cancellationToken);
        Task<bool> ExistsBySlugExceptIdAsync(int bookMainCategoryId, string slug, int id, CancellationToken cancellationToken);
        Task<bool> AnyByBookMainCategoryIdAsync(int bookMainCategoryId, CancellationToken cancellationToken);

    }
}
