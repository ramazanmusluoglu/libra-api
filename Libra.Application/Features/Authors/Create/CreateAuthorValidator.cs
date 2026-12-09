using FluentValidation;

namespace Libra.Application.Features.Authors.Create
{
    public sealed class CreateAuthorValidator : AbstractValidator<CreateAuthorCommand>
    {
        public CreateAuthorValidator()
        {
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
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug yalnızca küçük harfler, rakamlar ve kelimeler arasında tire içerebilir.");

            RuleFor(p => p.Biography)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Yazar biyografisi boş olamaz.");

        }
    }
}
