namespace Libra.Api.Contracts.Authentication
{
    /// <summary>Yeni kullanıcı kayıt bilgileri.</summary>
    /// <example>{"firstName":"Ramazan","lastName":"Musluoğlu","email":"ramazan@example.com","password":"StrongPassword123!"}</example>
    public sealed record RegisterRequest(string FirstName, string LastName, string Email, string Password);
}
