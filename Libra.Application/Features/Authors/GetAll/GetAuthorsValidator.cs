using FluentValidation;

namespace Libra.Application.Features.Authors.GetAll
{
    public sealed class GetAuthorsValidator : AbstractValidator<GetAuthorsQuery>
    {
        private static readonly string[] AllowedSortFields = ["name", "id"];

        private static readonly string[] AllowedDirections = ["asc", "desc"];

        public GetAuthorsValidator()
        {
            RuleFor(p => p.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Sayfa numarası en az 1 olmalıdır.");

            RuleFor(p => p.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");

            RuleFor(p => p.Search)
                .MaximumLength(100).WithMessage("Arama metni en fazla 100 karakter olabilir.");

            RuleFor(p => p.Sort)
                .Must(sort => AllowedSortFields.Contains(sort, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Sıralama alanı yalnızca name veya id olabilir.");

            RuleFor(p => p.Direction)
                .Must(direction => AllowedDirections.Contains(direction, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Sıralama yönü yalnızca asc veya desc olabilir.");
        }
    }
}
