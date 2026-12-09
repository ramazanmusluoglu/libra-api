namespace Libra.Application.Features.Authors.GetById
{
    public sealed record GetByIdAuthorResult(
        string Name,
        string Surname,
        string Slug,
        string Biography,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);
}
