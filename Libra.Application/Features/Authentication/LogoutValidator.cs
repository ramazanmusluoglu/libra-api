using FluentValidation;

namespace Libra.Application.Features.Authentication
{
    public sealed class LogoutValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token boş olamaz.");
        }
    }
}
