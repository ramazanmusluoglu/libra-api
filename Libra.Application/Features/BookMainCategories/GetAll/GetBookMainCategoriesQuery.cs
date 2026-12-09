namespace Libra.Application.Features.BookMainCategories.GetAll
{
    public sealed record GetBookMainCategoriesQuery(
        int PageNumber = 1,
        int PageSize = 20,
        string? Search = null,
        string Sort = "name",
        string Direction = "asc");
}
