using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Pagination;

namespace Libra.Application.Features.Books.GetAll
{
    public sealed class GetBooksHandler
    {
        private readonly IBookRepository _bookRepository;
        private readonly IValidator<GetBooksQuery> _validator;

        public GetBooksHandler(
            IBookRepository bookRepository,
            IValidator<GetBooksQuery> validator)
        {
            _bookRepository = bookRepository;
            _validator = validator;
        }

        public async Task<PagedResult<GetBookListItem>> HandleAsync(GetBooksQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            return await _bookRepository.GetPageAsync(
                query.PageNumber,
                query.PageSize,
                query.Search,
                query.Sort,
                query.Direction,
                cancellationToken);

        }
    }
}
