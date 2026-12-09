using Libra.Domain.Entities;

namespace Libra.Application.Abstractions.Authentication
{
    public interface IAccessTokenProvider
    {
        AccessTokenResult Create(User user);
    }
}
