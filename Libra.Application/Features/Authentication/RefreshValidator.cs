using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class RefreshValidator : AbstractValidator<RefreshCommand>
    {
        public RefreshValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token boş olamaz.");
        }
    }
}
