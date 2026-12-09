namespace Libra.Api.Contracts.Authentication
{
    /// <summary>Kullanıcı giriş bilgileri.</summary>
    /// <example>{"email":"ramazan@example.com","password":"StrongPassword123!"}</example>
    public sealed record LoginRequest(string Email, string Password);
}
