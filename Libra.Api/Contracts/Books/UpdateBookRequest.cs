namespace Libra.Api.Contracts.Books
{
    public sealed record UpdateBookRequest(
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string Isbn,
        int PageSize);
}
