namespace Libra.Api.Contracts.Authors
{
    public sealed record UpdateAuthorRequest(
        string Name,
        string Surname,
        string Slug,
        string Biography);
}
