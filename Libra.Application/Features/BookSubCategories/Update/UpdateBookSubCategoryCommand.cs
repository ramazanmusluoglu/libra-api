namespace Libra.Application.Features.BookSubCategories.Update
{
    public sealed record UpdateBookSubCategoryCommand(int Id, string Name, string Slug, int BookMainCategoryId);
}
