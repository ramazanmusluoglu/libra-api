using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authors.Update
{
    public sealed class UpdateAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateAuthorCommand> _validator;

        public UpdateAuthorHandler(
            IAuthorRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<UpdateAuthorCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(UpdateAuthorCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var author = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (author is null)
                throw new NotFoundException($"'{command.Id}' Kimliğine ait yazar bulunamadı.");

            bool slugExists = await _repository.ExistsBySlugExceptIdAsync(command.Slug, command.Id, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' slug değerine sahip başka bir yazar zaten var.");

            author.Update(
                command.Name,
                command.Surname,
                command.Slug,
                command.Biography);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }


    }
}
