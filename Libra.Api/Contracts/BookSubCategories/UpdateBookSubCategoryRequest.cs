namespace Libra.Api.Contracts.BookSubCategories
{
    /// <summary>Alt kategori güncelleme bilgileri.</summary>
    /// <example>{"name":"Tarihî Roman","slug":"tarihi-roman","bookMainCategoryId":1}</example>
    public sealed record UpdateBookSubCategoryRequest(string Name, string Slug, int BookMainCategoryId);
}
