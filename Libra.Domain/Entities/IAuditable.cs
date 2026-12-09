namespace Libra.Domain.Entities
{
    public interface IAuditable
    {
        DateTimeOffset CreatedAtUtc { get; }
        DateTimeOffset? UpdatedAtUtc { get; }
    }

    public interface ISoftDeletable
    {
        DateTimeOffset? DeletedAtUtc { get; }
    }
}
