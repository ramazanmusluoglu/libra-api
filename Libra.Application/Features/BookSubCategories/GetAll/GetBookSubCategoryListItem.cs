namespace Libra.Application.Features.BookSubCategories.GetAll
{
    public sealed record GetBookSubCategoryListItem(
        int Id,
        string Name,
        string Slug,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc,
        int BookMainCategoryId,
        string BookMainCategoryName
        );
}
