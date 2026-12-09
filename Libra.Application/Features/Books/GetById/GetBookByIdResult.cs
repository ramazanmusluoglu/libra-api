namespace Libra.Application.Features.Books.GetById
{
    public sealed record GetBookByIdResult(
        int Id,
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string Isbn,
        int PageSize,
        string BookSubCategoryName,
        string AuthorName,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);
}
