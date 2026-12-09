using FluentValidation;

namespace Libra.Application.Features.Authors.Update
{
    public sealed class UpdateAuthorValidator : AbstractValidator<UpdateAuthorCommand>
    {
        public UpdateAuthorValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("Yazar kimliği sıfırdan büyük olmalıdır.");

            RuleFor(p => p.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Yazar adı boş olamaz.")
                .MaximumLength(50).WithMessage("Yazar adı en fazla 50 karakter olabilir.");

            RuleFor(p => p.Surname)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Yazar soyadı boş olamaz.")
                .MaximumLength(50).WithMessage("Yazar soyadı en fazla 50 karakter olabilir.");

            RuleFor(p => p.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Slug boş olamaz.")
                .MaximumLength(100).WithMessage("Slug en fazla 100 karakter olabilir.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harf, rakam ve kelimeler arasında tire içerebilir.");

            RuleFor(p => p.Biography)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Biyografi boş olamaz.")
                .MaximumLength(1000).WithMessage("Biyografi en fazla 1000 karakter olabilir.");

        }
    }
}
