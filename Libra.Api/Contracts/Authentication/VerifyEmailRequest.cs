namespace Libra.Api.Contracts.Authentication
{
    /// <summary>E-posta adresini doğrulamak için kullanılan token.</summary>
    /// <example>{"token":"0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF"}</example>
    public sealed record VerifyEmailRequest(string Token);
}
