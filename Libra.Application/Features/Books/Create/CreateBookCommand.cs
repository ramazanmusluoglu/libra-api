namespace Libra.Application.Features.Books.Create
{
    public sealed record CreateBookCommand(
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string Isbn,
        int PageSize);
}
