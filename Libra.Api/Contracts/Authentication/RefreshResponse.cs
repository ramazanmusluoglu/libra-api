namespace Libra.Api.Contracts.Authentication
{
    public sealed record RefreshResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);
}
