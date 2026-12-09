namespace Libra.Api.Contracts.Authentication
{
    public sealed record CurrentUserResponse(int Id, string Email, string Role);
}
