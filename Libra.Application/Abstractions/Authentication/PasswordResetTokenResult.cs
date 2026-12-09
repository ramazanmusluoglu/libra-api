namespace Libra.Application.Abstractions.Authentication
{
    public sealed record PasswordResetTokenResult(
       string Token,
       string TokenHash,
       DateTimeOffset ExpiresAtUtc);
}
