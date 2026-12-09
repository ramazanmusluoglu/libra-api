using FluentValidation;

namespace Libra.Application.Features.BookSubCategories.Update
{
    public sealed class UpdateBookSubCategoryValidator : AbstractValidator<UpdateBookSubCategoryCommand>
    {
        public UpdateBookSubCategoryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Alt kategori kimliği sıfırdan büyük olmalıdır.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Alt kategori adı boş olamaz.")
                .MaximumLength(100).WithMessage("Alt kategori adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Slug boş olamaz.")
                .MaximumLength(150).WithMessage("Slug en fazla 150 karakter olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harf, rakam ve kelimeler arasında tire içerebilir.");

            RuleFor(x => x.BookMainCategoryId)
                .GreaterThan(0).WithMessage("Ana kategori kimliği sıfırdan büyük olmalıdır.");
        }
    }
}
