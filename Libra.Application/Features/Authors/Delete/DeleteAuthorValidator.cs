using FluentValidation;

namespace Libra.Application.Features.Authors.Delete
{
    public sealed class DeleteAuthorValidator : AbstractValidator<DeleteAuthorCommand>
    {
        public DeleteAuthorValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("Yazar kimliği 0'dan büyük olmalıdır.");
        }
    }
}
