using FluentValidation;
using FluentValidation.Results;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Books.Update
{
    public sealed class UpdateBookHandler
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateBookCommand> _validator;
        private readonly IBookSubCategoryRepository _categoryRepository;
        private readonly IAuthorRepository _authorRepository;

        public UpdateBookHandler(
            IBookRepository bookRepository,
            IUnitOfWork unitOfWork,
            IValidator<UpdateBookCommand> validator,
            IBookSubCategoryRepository categoryRepository,
            IAuthorRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _categoryRepository = categoryRepository;
            _authorRepository = authorRepository;
        }

        public async Task HandleAsync(UpdateBookCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var book = await _bookRepository.GetByIdAsync(command.Id, cancellationToken);

            if (book == null)
                throw new NotFoundException($"'{command.Id}' kimliğine sahip kitap bulunamadı.");

            var slugExists = await _bookRepository.ExistsBySlugExceptionIdAsync(command.Slug, command.Id, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' slug değeri başka bir kitap tarafından zaten kullanılıyor.");

            var category = await _categoryRepository.GetByIdAsync(command.BookSubCategoryId, cancellationToken);

            if (category is null)
                throw new ValidationException([new ValidationFailure(nameof(command.BookSubCategoryId), "Belirtilen Kitap alt kategorisi bulunamadı.")]);

            var author = await _authorRepository.GetByIdAsync(command.AuthorId, cancellationToken);

            if (author is null)
                throw new ValidationException([new ValidationFailure(nameof(command.AuthorId), "Belirtilen Yazar bulunamadı.")]);


            book.Update(
                command.Name,
                command.Slug,
                command.BookSubCategoryId,
                command.AuthorId,
                command.Isbn,
                command.PageSize);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }

    }
}
