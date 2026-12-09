namespace Libra.Api.Contracts.BookSubCategories
{
    /// <summary>Yeni alt kategori oluşturmak için gönderilen bilgiler.</summary>
    /// <example>{"bookMainCategoryId":1,"name":"Bilim Kurgu","slug":"bilim-kurgu"}</example>
    public sealed record CreateBookSubCategoryRequest(int BookMainCategoryId, string Name, string Slug);
}
