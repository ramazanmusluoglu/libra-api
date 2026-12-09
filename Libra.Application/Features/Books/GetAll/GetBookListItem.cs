namespace Libra.Application.Features.Books.GetAll
{
    public sealed record GetBookListItem(
        int Id,
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string ISBN,
        int PageSize,
        string BookSubCategoryName,
        string AuthorName,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);
}
