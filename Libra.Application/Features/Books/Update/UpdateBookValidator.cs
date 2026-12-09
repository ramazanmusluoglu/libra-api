using FluentValidation;

namespace Libra.Application.Features.Books.Update
{
    public sealed class UpdateBookValidator : AbstractValidator<UpdateBookCommand>
    {
        public UpdateBookValidator()
        {
            RuleFor(p => p.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kitap adı boş olamaz.")
                .MaximumLength(50).WithMessage("Kitap adı en fazla 50 karakter olabilir.");

            RuleFor(p => p.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Slug alanı boş olamaz.")
                .MaximumLength(50).WithMessage("Slug en fazla 50 karakter olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harf, rakam ve kelimeler arasında tire içerebilir.");

            RuleFor(p => p.BookSubCategoryId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Alt kategori kimliği 0'dan büyük olmalıdır.");

            RuleFor(p => p.AuthorId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Yazar kimliği 0'dan büyük olmalıdır.");

            RuleFor(p => p.Isbn)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("ISBN Numarası boş olamaz.")
                .MaximumLength(20).WithMessage("ISBN numarası en fazla 20 karakter olabilir.");

            RuleFor(p => p.PageSize)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Sayfa Sayısı 0'dan büyük olmalıdır.");

        }
    }
}
