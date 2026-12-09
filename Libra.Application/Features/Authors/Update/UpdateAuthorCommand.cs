namespace Libra.Application.Features.Authors.Update
{
    public sealed record UpdateAuthorCommand(
        int Id,
        string Name,
        string Surname,
        string Slug,
        string Biography);
}
