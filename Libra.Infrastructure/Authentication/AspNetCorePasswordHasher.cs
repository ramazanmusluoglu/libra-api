using Libra.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Libra.Infrastructure.Authentication
{
    public sealed class AspNetCorePasswordHasher : IPasswordHasher
    {
        private static readonly object UserContext = new();

        private readonly PasswordHasher<object> _passwordHasher = new();

        public string Hash(string password)
        {
            return _passwordHasher.HashPassword(UserContext, password);
        }

        public bool Verify(string passwordHash, string providedPassword)
        {
            PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(UserContext, passwordHash, providedPassword);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
