using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authors.Create
{
    public sealed class CreateAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateAuthorCommand> _validator;

        public CreateAuthorHandler(IAuthorRepository repository, IUnitOfWork unitOfWork, IValidator<CreateAuthorCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<int> HandleAsync(CreateAuthorCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            bool slugExists = await _repository.ExistsBySlugAsync(command.Slug, cancellationToken);
            if (slugExists)
                throw new ConflictException($"'{command.Slug}' Slug değerine sahip bir yazar zaten var.");

            var category = new Author(command.Name, command.Surname, command.Slug, command.Biography);
            _repository.Add(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return category.Id;

        }


    }
}
