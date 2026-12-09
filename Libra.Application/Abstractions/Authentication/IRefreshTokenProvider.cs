namespace Libra.Application.Abstractions.Authentication
{
    public interface IRefreshTokenProvider
    {
        RefreshTokenResult Create();

        string ComputeHash(string token);
    }
}
