using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Books.Delete
{
    public sealed class DeleteBookHandler
    {
        private readonly IBookRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<DeleteBookCommand> _validator;

        public DeleteBookHandler(
            IBookRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<DeleteBookCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(DeleteBookCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var book = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (book == null)
                throw new NotFoundException($"'{command.Id}' kimliğine sahip bir kitap bulunamadı.");

            _repository.Remove(book);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }

    }
}
