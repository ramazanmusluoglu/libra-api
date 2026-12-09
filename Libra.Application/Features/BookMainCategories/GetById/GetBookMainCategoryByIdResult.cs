namespace Libra.Application.Features.BookMainCategories.GetById
{
    public sealed record GetBookMainCategoryByIdResult(int Id, string Name, string Slug, DateTimeOffset CreatedAtUtc, DateTimeOffset? UpdatedAtUtc);
}
