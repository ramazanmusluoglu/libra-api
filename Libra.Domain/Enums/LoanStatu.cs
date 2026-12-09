namespace Libra.Domain.Enums
{
    public enum LoanStatu
    {
        Borrowed = 1, // ödünç verildi
        Returned = 2, // iade edildi
        Overdue = 3,  // iade süresi geçti
        Lost = 4      // kayıp
    }
}
