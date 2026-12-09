namespace Libra.Api.Contracts.Books
{
    public sealed record GetBookByIdResponse(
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
