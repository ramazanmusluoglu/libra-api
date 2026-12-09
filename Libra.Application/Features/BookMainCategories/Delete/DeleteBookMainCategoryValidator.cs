using FluentValidation;

namespace Libra.Application.Features.BookMainCategories.Delete
{
    public sealed class DeleteBookMainCategoryValidator : AbstractValidator<DeleteBookMainCategoryCommand>
    {
        public DeleteBookMainCategoryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Ana kategori kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
