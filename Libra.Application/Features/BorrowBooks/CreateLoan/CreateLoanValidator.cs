using FluentValidation;

namespace Libra.Application.Features.BorrowBooks.CreateLoan
{
    public sealed class CreateLoanValidator : AbstractValidator<CreateLoanCommand>
    {
        public CreateLoanValidator()
        {
            RuleFor(p => p.UserId)
                .GreaterThan(0).WithMessage("Kullanıcı kimliği 0'dan büyük olmalıdır.");

            RuleFor(p => p.BookId)
                .GreaterThan(0).WithMessage("Kitap kimliği 0'dan büyük olmalıdır.");
        }
    }
}
