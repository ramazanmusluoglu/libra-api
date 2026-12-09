using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.BookMainCategories.Create
{
    public sealed class CreateBookMainCategoryHandler
    {
        private readonly IBookMainCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateBookMainCategoryCommand> _validator;

        public CreateBookMainCategoryHandler(IBookMainCategoryRepository repository, IUnitOfWork unitOfWork, IValidator<CreateBookMainCategoryCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<int> HandleAsync(CreateBookMainCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);
            bool slugExists = await _repository.ExistsBySlugAsync(command.Slug, cancellationToken);

            if (slugExists)
            {
                throw new ConflictException($"'{command.Slug}' Slug değerine sahip bir ana kategori zaten var.");
            }

            var category = new BookMainCategory(command.Name, command.Slug);
            _repository.Add(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return category.Id;
        }


    }
}
