namespace Libra.Application.Features.BookMainCategories.Create
{
    // bu bir entity veya veritabanı modeli değildir. Application katmanına gönderilen işlem talebidir. 
    public sealed record CreateBookMainCategoryCommand(string Name, string Slug); // record kullanmamın sebebi, command ın yalnızca veri taşıması ve oluşturulduktan sonra değiştirilmemesidir.
}
