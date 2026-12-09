using FluentValidation;

namespace Libra.Application.Features.Authors.GetById
{
    public sealed class GetByIdAuthorValidator : AbstractValidator<GetByIdAuthorQuery>
    {
        public GetByIdAuthorValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Yazar kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
