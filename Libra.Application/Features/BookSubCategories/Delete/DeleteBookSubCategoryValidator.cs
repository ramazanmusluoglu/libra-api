using FluentValidation;

namespace Libra.Application.Features.BookSubCategories.Delete
{
    public sealed class DeleteBookSubCategoryValidator : AbstractValidator<DeleteBookSubCategoryCommand>
    {
        public DeleteBookSubCategoryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Alt kategori kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
