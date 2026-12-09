namespace Libra.Application.Abstractions.Authentication
{
    public interface IPasswordResetTokenProvider
    {
        PasswordResetTokenResult Create();

        string ComputeHash(string token);
    }
}
