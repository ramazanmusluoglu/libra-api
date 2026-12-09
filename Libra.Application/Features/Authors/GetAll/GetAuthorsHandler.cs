using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;

namespace Libra.Application.Features.Authors.GetAll
{
    public sealed class GetAuthorsHandler
    {
        private readonly IAuthorRepository _repository;
        private readonly IValidator<GetAuthorsQuery> _validator;

        public GetAuthorsHandler(
            IAuthorRepository repository,
            IValidator<GetAuthorsQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PagedResult<GetAuthorListItem>> HandleAsync(GetAuthorsQuery query, CancellationToken cancellationToken)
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
