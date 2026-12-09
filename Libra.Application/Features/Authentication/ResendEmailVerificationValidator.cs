using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class ResendEmailVerificationValidator : AbstractValidator<ResendEmailVerificationCommand>
    {
        public ResendEmailVerificationValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("E-posta adresi boş olamaz.")
                .MaximumLength(256).WithMessage("E-posta adresi en fazla 256 karakter olabilir.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girilmelidir.");
        }
    }
}
