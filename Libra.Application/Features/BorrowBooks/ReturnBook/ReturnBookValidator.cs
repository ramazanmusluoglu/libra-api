using FluentValidation;

namespace Libra.Application.Features.BorrowBooks.ReturnBook
{
    public class ReturnBookValidator : AbstractValidator<ReturnBookCommand>
    {
        public ReturnBookValidator()
        {
            RuleFor(p => p.BookId)
                .GreaterThan(0).WithMessage("Kitap kimliği 0'dan büyük olmalıdır.");
        }
    }
}
