namespace Libra.Application.Features.Books.GetAll
{
    public sealed record GetBooksQuery(
        int PageNumber = 1,
        int PageSize = 20,
        string? Search = null,
        string Sort = "name",
        string Direction = "asc");
}
