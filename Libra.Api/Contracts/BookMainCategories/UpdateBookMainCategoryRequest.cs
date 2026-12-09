namespace Libra.Api.Contracts.BookMainCategories
{
    /// <summary>Ana kategori güncelleme bilgileri.</summary>
    /// <example>{"name":"Dünya Klasikleri","slug":"dunya-klasikleri"}</example>
    public sealed record UpdateBookMainCategoryRequest(string Name, string Slug);
}
