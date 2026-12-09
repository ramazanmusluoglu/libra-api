namespace Libra.Application.Features.Authors.GetAll
{
    public sealed record GetAuthorListItem(
        int Id,
        string Name,
        string Surname,
        string Slug,
        string Biography,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc)
    {
    }
}
