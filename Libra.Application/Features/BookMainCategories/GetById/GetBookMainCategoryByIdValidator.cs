using FluentValidation;

namespace Libra.Application.Features.BookMainCategories.GetById
{
    public sealed class GetBookMainCategoryByIdValidator : AbstractValidator<GetBookMainCategoryByIdQuery>
    {
        public GetBookMainCategoryByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Ana kategori kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
