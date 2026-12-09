using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Books.GetById
{
    public sealed class GetBookByIdHandler
    {
        private readonly IBookRepository _bookRepository;
        private readonly IValidator<GetBookByIdQuery> _validator;

        public GetBookByIdHandler(
            IBookRepository bookRepository,
            IValidator<GetBookByIdQuery> validator)
        {
            _bookRepository = bookRepository;
            _validator = validator;
        }

        public async Task<GetBookByIdResult> HandleAsync(GetBookByIdQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            var book = await _bookRepository.GetByIdAsync(query.Id, cancellationToken);

            if (book == null)
                throw new NotFoundException($"'{query.Id}' kimliğine sahip bir kitap bulunamadı.");

            return new GetBookByIdResult(
                book.Id,
                book.Name,
                book.Slug,
                book.BookSubCategoryId,
                book.AuthorId,
                book.ISBN,
                book.PageSize,
                book.BookSubCategory.Name,
                $"{book.Author.Name} {book.Author.Surname}",
                book.CreatedAtUtc,
                book.UpdatedAtUtc);

        }


    }
}
