namespace Libra.Application.Features.Authentication
{
    public sealed record RefreshResult(
     string AccessToken,
     DateTimeOffset AccessTokenExpiresAtUtc,
     string RefreshToken,
     DateTimeOffset RefreshTokenExpiresAtUtc);
}
