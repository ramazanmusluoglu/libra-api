namespace Libra.Api.Contracts.BookMainCategories
{
    /// <summary>Yeni ana kategori oluşturmak için gönderilen bilgiler.</summary>
    /// <example>{"name":"Roman","slug":"roman"}</example>
    public sealed record CreateBookMainCategoryRequest(string Name, string Slug);
}
