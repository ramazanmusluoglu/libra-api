using Libra.Domain.Enums;

namespace Libra.Api.Contracts.Users
{
    public sealed record GetUserByIdResponse(
        string Name,
        string Surname,
        string Email,
        UserRole UserRole);
}
