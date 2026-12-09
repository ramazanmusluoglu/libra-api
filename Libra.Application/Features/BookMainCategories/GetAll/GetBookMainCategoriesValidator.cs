using FluentValidation;

namespace Libra.Application.Features.BookMainCategories.GetAll
{
    public sealed class GetBookMainCategoriesValidator : AbstractValidator<GetBookMainCategoriesQuery>
    {
        private static readonly string[] AllowedSortFields =
        [
            "name", "id"
        ];

        private static readonly string[] AllowedDirections =
        [
            "asc", "desc"
        ];

        public GetBookMainCategoriesValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Sayfa numarası en az 1 olmalıdır.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");

            RuleFor(x => x.Search)
                .MaximumLength(100).WithMessage("Arama metni en fazla 100 karakter olabilir.");

            RuleFor(x => x.Sort)
                .Must(sort => AllowedSortFields.Contains(sort, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Sıralama alanı yalnızca name veya id olabilir.");

            RuleFor(x => x.Direction)
                .Must(direction => AllowedDirections.Contains(direction, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Sıralama yönü yalnızca asc veya desc olabilir.");
        }
    }
}
