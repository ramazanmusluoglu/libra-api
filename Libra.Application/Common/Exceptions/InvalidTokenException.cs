namespace Libra.Application.Common.Exceptions
{
    public sealed class InvalidTokenException(string message) : Exception(message);
}
