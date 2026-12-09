using FluentValidation;

namespace Libra.Application.Features.BorrowBooks.ReturnBook
{
    public sealed class PayPenaltyValidator : AbstractValidator<PayPenaltyCommand>
    {
        public PayPenaltyValidator()
        {
            RuleFor(p => p.BorrowId)
                .GreaterThan(0).WithMessage("İade Kimliği 0'dan Büyük Olmalıdır.");
        }
    }
}
