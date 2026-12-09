using FluentValidation;

namespace Libra.Application.Features.Books.Delete
{
    public sealed class DeleteBookValidator : AbstractValidator<DeleteBookCommand>
    {
        public DeleteBookValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("Kitap kimliği 0'dan büyük olmalıdır.");
        }
    }
}
