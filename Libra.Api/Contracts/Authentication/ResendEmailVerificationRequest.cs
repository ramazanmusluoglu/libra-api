namespace Libra.Api.Contracts.Authentication
{
    /// <summary>
    /// E-posta doğrulama mesajının yeniden gönderileceği adres.
    /// </summary>
    /// <example>{"email":"user@example.com"}</example>
    public sealed record ResendEmailVerificationRequest(string Email);
}
