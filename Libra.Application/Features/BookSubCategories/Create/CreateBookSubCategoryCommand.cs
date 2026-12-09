namespace Libra.Application.Features.BookSubCategories.Create
{
    public sealed record CreateBookSubCategoryCommand(string Name, string Slug, int BookMainCategoryId);
}
