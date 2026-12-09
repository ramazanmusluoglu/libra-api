namespace Libra.Api.Contracts.Authentication
{
    /// <summary>
    /// Parola sıfırlama tokenı ve yeni parola.
    /// </summary>
    /// <example>{"token":"0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF","newPassword":"NewStrongPassword123!"}</example>
    public sealed record ResetPasswordRequest(string Token, string NewPassword);
}
