using FluentValidation;

namespace Libra.Application.Features.Books.Create
{
    public sealed class CreateBookValidator : AbstractValidator<CreateBookCommand>
    {
        public CreateBookValidator()
        {
            RuleFor(p => p.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kitap adı boş olamaz.")
                .MaximumLength(50).WithMessage("Kitap adı en fazla 50 karakter olabilir.");

            RuleFor(p => p.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kitap slug alanı boş olamaz.")
                .MaximumLength(50).WithMessage("Kitap slug alanı en fazla 50 karakter olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harfler, rakamlar ve kelimeler arasında tire içerebilir.");

            RuleFor(p => p.BookSubCategoryId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Alt kategori kimliği 0'dan büyük olmalıdır.");

            RuleFor(p => p.AuthorId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Yazar kimliği 0'dan büyük olmalıdır.");

            RuleFor(p => p.Isbn)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kitap ISBN alanı boş olamaz.")
                .MaximumLength(20).WithMessage("Kitap ISBN alanı en fazla 20 karakter olabilir.");

            RuleFor(p => p.PageSize)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Sayfa sayısı 0'dan büyük olmalıdır.");

        }
    }
}
