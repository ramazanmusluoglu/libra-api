namespace Libra.Application.Features.Authors.Create
{
    public sealed record CreateAuthorCommand(string Name, string Surname, string Slug, string Biography)
    {
    }
}
