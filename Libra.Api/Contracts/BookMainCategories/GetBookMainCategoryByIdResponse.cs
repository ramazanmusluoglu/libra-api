namespace Libra.Api.Contracts.BookMainCategories
{
    public sealed record GetBookMainCategoryByIdResponse(int Id, string Name, string Slug, DateTimeOffset CreatedAtUtc, DateTimeOffset? UpdatedAtUtc);
}
