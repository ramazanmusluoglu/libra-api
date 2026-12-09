namespace Libra.Api.Contracts.Authentication
{
    /// <summary>Sonlandırılacak oturuma ait refresh token.</summary>
    /// <example>{"refreshToken":"refresh-token-value"}</example>
    public sealed record LogoutRequest(string RefreshToken);
}
