namespace Libra.Application.Common.Exceptions
{
    public sealed class ConcurrentUpdateException(Exception innerException)
        : Exception("Kayıt başka bir işlem sırasında değiştirildi.", innerException)
    {
    }
}
