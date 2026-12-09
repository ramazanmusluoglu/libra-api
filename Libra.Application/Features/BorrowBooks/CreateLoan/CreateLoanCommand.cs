namespace Libra.Application.Features.BorrowBooks.CreateLoan
{
    public sealed record CreateLoanCommand(
        int UserId,
        int BookId);
}
