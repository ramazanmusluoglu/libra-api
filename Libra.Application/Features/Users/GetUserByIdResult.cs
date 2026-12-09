using Libra.Domain.Enums;

namespace Libra.Application.Features.Users
{
    public sealed record GetUserByIdResult(
        string Name,
        string Surname,
        string Email,
        UserRole UserRole);
}
