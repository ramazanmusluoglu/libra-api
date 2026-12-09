using FluentValidation;

namespace Libra.Application.Features.BookMainCategories.Create
{
    public sealed class CreateBookMainCategoryValidator : AbstractValidator<CreateBookMainCategoryCommand>
    {
        public CreateBookMainCategoryValidator()
        {
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Ana Kategori Adı Boş Olamaz.")
                .MaximumLength(100).WithMessage("Ana Kategori Adı En Fazla 100 Karakter Olabilir.");

            RuleFor(x => x.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Slug Boş Olamaz.")
                .MaximumLength(150).WithMessage("Ana Kategori Slug En Fazla 150 Karakter Olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harfler, rakamlar ve kelimeler arasında tire içerebilir.");
        }
    }
}
