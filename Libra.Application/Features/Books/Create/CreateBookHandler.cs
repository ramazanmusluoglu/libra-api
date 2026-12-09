using FluentValidation;
using FluentValidation.Results;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Books.Create
{
    public sealed class CreateBookHandler
    {
        private readonly IBookRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateBookCommand> _validator;
        private readonly IBookSubCategoryRepository _categoryRepository;
        private readonly IAuthorRepository _authorRepository;

        public CreateBookHandler(
            IBookRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<CreateBookCommand> validator,
            IBookSubCategoryRepository categoryRepository,
            IAuthorRepository authorRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _categoryRepository = categoryRepository;
            _authorRepository = authorRepository;
        }

        public async Task<int> HandleAsync(CreateBookCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var slugExists = await _repository.ExistsBySlugAsync(command.Slug, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' Slug değerine sahip bir kitap zaten var.");

            var category = await _categoryRepository.GetByIdAsync(command.BookSubCategoryId, cancellationToken);

            if (category is null)
                throw new ValidationException([new ValidationFailure(nameof(command.BookSubCategoryId), "Belirtilen Kitap alt kategorisi bulunamadı.")]);

            var author = await _authorRepository.GetByIdAsync(command.AuthorId, cancellationToken);

            if (author is null)
                throw new ValidationException([new ValidationFailure(nameof(command.AuthorId), "Belirtilen Yazar bulunamadı.")]);

            var book = new Book(
                command.Name,
                command.Slug,
                command.BookSubCategoryId,
                command.AuthorId,
                command.Isbn,
                command.PageSize);

            _repository.Add(book);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return book.Id;
        }



    }
}
