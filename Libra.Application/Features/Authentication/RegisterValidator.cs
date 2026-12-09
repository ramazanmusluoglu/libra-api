using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Ad boş olamaz.")
                .MaximumLength(100)
                .WithMessage("Ad en fazla 100 karakter olabilir.");

            RuleFor(x => x.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Soyad boş olamaz.")
                .MaximumLength(100)
                .WithMessage("Soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("E-posta adresi boş olamaz.")
                .MaximumLength(256)
                .WithMessage("E-posta adresi en fazla 256 karakter olabilir.")
                .EmailAddress()
                .WithMessage("Geçerli bir e-posta adresi girilmelidir.");

            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Parola boş olamaz.")
                .MinimumLength(12)
                .WithMessage("Parola en az 12 karakter olmalıdır.")
                .MaximumLength(128)
                .WithMessage("Parola en fazla 128 karakter olabilir.");
        }
    }
}
