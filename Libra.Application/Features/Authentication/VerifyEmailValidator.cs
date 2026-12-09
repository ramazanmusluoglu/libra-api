using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class VerifyEmailValidator : AbstractValidator<VerifyEmailCommand>
    {
        public VerifyEmailValidator()
        {
            RuleFor(x => x.Token)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("E-posta doğrulama tokenı boş olamaz.")
                .Length(64)
                .WithMessage(
                    "E-posta doğrulama tokenı 64 karakter olmalıdır.")
                .Matches("^[A-Fa-f0-9]+$")
                .WithMessage(
                    "E-posta doğrulama tokenı geçerli formatta değil.");
        }
    }
}
