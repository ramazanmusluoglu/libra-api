namespace Libra.Application.Features.BookMainCategories.Update
{
    public sealed record UpdateBookMainCategoryCommand(int Id, string Name, string Slug);
}
