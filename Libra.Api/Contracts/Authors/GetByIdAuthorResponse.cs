namespace Libra.Api.Contracts.Authors
{
    public sealed record GetByIdAuthorResponse(
        string Name,
        string Surname,
        string Slug,
        string Biography,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);
}
