using Libra.Application.Abstractions.Authentication;
using Libra.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Libra.Infrastructure.Authentication
{
    public sealed class JwtAccessTokenProvider(IOptions<JwtOptions> options) : IAccessTokenProvider
    {
        private readonly JwtOptions _options = options.Value;

        public AccessTokenResult Create(User user)
        {
            string jti = Guid.NewGuid().ToString("N");

            var now = DateTimeOffset.UtcNow;
            var expiresAtUtc = now.AddMinutes(_options.AccessTokenMinutes);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, jti),
            new Claim(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64), new Claim("role", user.Role.ToString())
        };

            var keyBytes = Convert.FromBase64String(_options.SigningKey);
            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: now.UtcDateTime,
                expires: expiresAtUtc.UtcDateTime,
                signingCredentials: credentials);

            string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

            return new AccessTokenResult(tokenValue, expiresAtUtc, jti);
        }
    }
}
