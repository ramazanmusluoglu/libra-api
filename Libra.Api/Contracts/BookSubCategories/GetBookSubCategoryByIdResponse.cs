namespace Libra.Api.Contracts.BookSubCategories
{
    public sealed record GetBookSubCategoryByIdResponse(
        int Id,
        string Name,
        string Slug,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc,
        int BookMainCategoryId,
        string BookMainCategoryName);
}
