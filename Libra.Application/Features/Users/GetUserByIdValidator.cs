using FluentValidation;

namespace Libra.Application.Features.Users
{
    public sealed class GetUserByIdValidator : AbstractValidator<GetUserByIdQuery>
    {
        public GetUserByIdValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("Kullanıcı kimliği 0'dan büyük olmalıdır.");
        }
    }
}
