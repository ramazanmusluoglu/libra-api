namespace Libra.Api.Contracts.Authentication
{
    /// <summary>
    /// Parola sıfırlama bağlantısının gönderileceği e-posta.
    /// </summary>
    /// <example>{"email":"user@example.com"}</example>
    public sealed record ForgotPasswordRequest(string Email);
}
