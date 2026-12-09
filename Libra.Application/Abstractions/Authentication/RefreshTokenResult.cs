namespace Libra.Application.Abstractions.Authentication
{
    public sealed record RefreshTokenResult(string Token, string TokenHash, DateTimeOffset ExpiresAtUtc);
}
