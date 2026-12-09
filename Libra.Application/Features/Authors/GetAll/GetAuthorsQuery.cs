namespace Libra.Application.Features.Authors.GetAll
{
    public sealed record GetAuthorsQuery(
        int PageNumber = 1,
        int PageSize = 1,
        string? Search = null,
        string Sort = "name",
        string Direction = "asc");
}
