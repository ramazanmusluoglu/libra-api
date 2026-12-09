namespace Libra.Api.Contracts.Authentication
{
    /// <summary>Yeni token çifti üretmek için kullanılan refresh token.</summary>
    /// <example>{"refreshToken":"refresh-token-value"}</example>
    public sealed record RefreshRequest(string RefreshToken);
}
