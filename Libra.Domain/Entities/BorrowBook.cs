using Libra.Domain.Enums;

namespace Libra.Domain.Entities
{
    public sealed class BorrowBook : Entity<int>
    {
        private BorrowBook()
        {
            // EF Core için
        }

        public BorrowBook(
            int userId,
            int bookId,
            LoanStatu loanStatu,
            DateTimeOffset borrowDate,
            DateTimeOffset dueDate,
            DateTimeOffset? returnDate)
        {
            SetDetails(
                userId,
                bookId,
                loanStatu,
                borrowDate,
                dueDate,
                returnDate);
        }


        public void ReturnBook(decimal penaltyAmount)
        {
            if (penaltyAmount >= 0)
            {
                PenaltyPaidAmount = penaltyAmount;
            }
            else
            {
                ReturnDate = DateTimeOffset.UtcNow;
                LoanStatu = LoanStatu.Returned;
            }
        }

        public void PenaltyPaid()
        {
            PenaltyPaidDate = DateTimeOffset.UtcNow;
        }


        private void SetDetails(
            int userId,
            int bookId,
            LoanStatu loanStatu,
            DateTimeOffset borrowDate,
            DateTimeOffset dueDate,
            DateTimeOffset? returnDate)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId), "Kullanıcı kimliği 0'dan büyük olmalıdır.");

            if (bookId <= 0)
                throw new ArgumentOutOfRangeException(nameof(BookId), "Kitap kimliği 0'dan büyük olmalıdır.");


            UserId = userId;
            BookId = bookId;
            LoanStatu = LoanStatu.Borrowed;
            BorrowDate = borrowDate;
            DueDate = borrowDate.AddDays(14);
            ReturnDate = returnDate;

        }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;
        public int BookId { get; private set; }
        public Book Book { get; private set; } = null!;
        public LoanStatu LoanStatu { get; private set; }
        public DateTimeOffset BorrowDate { get; private set; } // ödünç alma tarihi
        public DateTimeOffset DueDate { get; private set; } // son iade tarihi
        public DateTimeOffset? ReturnDate { get; private set; } // iade etme tarihi
        public DateTimeOffset? PenaltyPaidDate { get; private set; } // ceza ödeme tarihi
        public decimal? PenaltyPaidAmount { get; private set; } // ceza tutarı
    }
}
