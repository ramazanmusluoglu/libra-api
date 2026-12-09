namespace Libra.Application.Features.BookSubCategories.GetAll
{
    public sealed record GetBookSubCategoriesQuery(
        int PageNumber = 1,
        int PageSize = 20,
        string? Search = null,
        string Sort = "name",
        string Direction = "asc");
}
