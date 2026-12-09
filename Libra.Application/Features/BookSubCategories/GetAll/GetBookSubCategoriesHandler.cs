using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;

namespace Libra.Application.Features.BookSubCategories.GetAll
{
    public sealed class GetBookSubCategoriesHandler
    {
        private readonly IBookSubCategoryRepository _repository;
        private readonly IValidator<GetBookSubCategoriesQuery> _validator;

        public GetBookSubCategoriesHandler(
            IBookSubCategoryRepository repository,
            IValidator<GetBookSubCategoriesQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PagedResult<GetBookSubCategoryListItem>> HandleAsync(GetBookSubCategoriesQuery query, CancellationToken cancellationToken)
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
