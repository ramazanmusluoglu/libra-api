namespace Libra.Api.Contracts.Books
{
    /// <summary>Yeni kitap oluşturmak için gönderilen bilgiler.</summary>
    public sealed record CreateBookRequest(
        string Name,
        string Slug,
        int BookSubCategoryId,
        int AuthorId,
        string Isbn,
        int PageSize
    );
}
