namespace Libra.Application.Abstractions.Authentication
{
    public sealed record EmailVerificationTokenResult(
         string Token,
         string TokenHash,
         DateTimeOffset ExpiresAtUtc);
}
