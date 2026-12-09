namespace Libra.Api.Contracts.Authors
{
    public sealed record GetAuthorsListItemResponse(
        string Name,
        string Surname,
        string Slug,
        string Biography,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);
}
