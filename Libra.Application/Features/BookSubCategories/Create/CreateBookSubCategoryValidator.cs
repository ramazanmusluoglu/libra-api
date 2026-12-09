using FluentValidation;

namespace Libra.Application.Features.BookSubCategories.Create
{
    public sealed class CreateBookSubCategoryValidator : AbstractValidator<CreateBookSubCategoryCommand>
    {
        public CreateBookSubCategoryValidator()
        {
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Alt Kategori Adı Boş Olamaz.")
                .MaximumLength(100).WithMessage("Alt Kategori Adı En Fazla 100 Karakter Olabilir.");

            RuleFor(x => x.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Slug Boş Olamaz.")
                .MaximumLength(150).WithMessage("Alt Kategori Slug En Fazla 150 Karakter Olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harfler, rakamlar ve kelimeler arasında tire içerebilir.");

            RuleFor(x => x.BookMainCategoryId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Ana Kategori ID 0'dan Büyük Olmalıdır.");

        }
    }
}
