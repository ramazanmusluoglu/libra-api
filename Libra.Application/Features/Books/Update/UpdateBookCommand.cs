namespace Libra.Application.Features.Books.Update
{
    public sealed record UpdateBookCommand(
        int Id,
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string Isbn,
        int PageSize);
}
