using FluentValidation;

namespace Libra.Application.Features.BookSubCategories.GetById
{
    public sealed class GetBookSubCategoryByIdValidator : AbstractValidator<GetBookSubCategoryByIdQuery>
    {
        public GetBookSubCategoryByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Alt kategori kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
