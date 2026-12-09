using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authors.Delete
{
    public sealed class DeleteAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<DeleteAuthorCommand> _validator;

        public DeleteAuthorHandler(
            IAuthorRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<DeleteAuthorCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }


        public async Task HandleAsync(DeleteAuthorCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var author = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (author is null)
                throw new NotFoundException($"'{command.Id}' Kimliğine ait yazar bulunamadı.");

            _repository.Remove(author);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

    }
}
