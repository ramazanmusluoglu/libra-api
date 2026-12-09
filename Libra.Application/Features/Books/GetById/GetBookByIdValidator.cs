using FluentValidation;

namespace Libra.Application.Features.Books.GetById
{
    public sealed class GetBookByIdValidator : AbstractValidator<GetBookByIdQuery>
    {
        public GetBookByIdValidator()
        {
            RuleFor(p => p.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Kitap kimliği 0'dan büyük olmalıdır.");

        }
    }
}
