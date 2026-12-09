namespace Libra.Api.Contracts.BorrowBooks
{
    public sealed record CreateBorrowBookRequest(
        int UserId,
        int BookId);
}
