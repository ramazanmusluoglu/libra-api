namespace Libra.Application.Abstractions.Authentication
{
    public interface IEmailVerificationTokenProvider
    {
        EmailVerificationTokenResult Create();

        string ComputeHash(string token);
    }
}
