using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Token)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Parola sıfırlama tokenı boş olamaz.")
                .Length(64)
                .WithMessage(
                    "Parola sıfırlama tokenı 64 karakter olmalıdır.")
                .Matches("^[A-Fa-f0-9]+$")
                .WithMessage(
                    "Parola sıfırlama tokenı geçerli formatta değil.");

            RuleFor(x => x.NewPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Yeni parola boş olamaz.")
                .MinimumLength(12)
                .WithMessage(
                    "Yeni parola en az 12 karakter olmalıdır.")
                .MaximumLength(128)
                .WithMessage(
                    "Yeni parola en fazla 128 karakter olabilir.");
        }
    }
}
