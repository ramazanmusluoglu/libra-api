using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;

namespace Libra.Application.Features.BookMainCategories.GetAll
{
    public sealed class GetBookMainCategoriesHandler
    {
        private readonly IBookMainCategoryRepository _repository;
        private readonly IValidator<GetBookMainCategoriesQuery> _validator;

        public GetBookMainCategoriesHandler(
            IBookMainCategoryRepository repository,
            IValidator<GetBookMainCategoriesQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PagedResult<GetBookMainCategoryListItem>> HandleAsync(GetBookMainCategoriesQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            return await _repository.GetPageAsync(
                query.PageNumber,
                query.PageSize,
                query.Search,
                query.Sort,
                query.Direction,
                cancellationToken);
        }
    }
}
