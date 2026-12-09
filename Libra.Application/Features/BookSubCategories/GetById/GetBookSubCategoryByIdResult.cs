namespace Libra.Application.Features.BookSubCategories.GetById
{
    public sealed record GetBookSubCategoryByIdResult(
        int Id,
        string Name,
        string Slug,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc,
        int BookMainCategoryId,
        string MainCategoryName);
}
