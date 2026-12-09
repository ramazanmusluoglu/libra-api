using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.BookSubCategories.Create
{
    public sealed class CreateBookSubCategoryHandler
    {
        private readonly IBookSubCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateBookSubCategoryCommand> _validator;
        private readonly IBookMainCategoryRepository _mainCategoryRepository;

        public CreateBookSubCategoryHandler(
            IBookSubCategoryRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<CreateBookSubCategoryCommand> validator,
            IBookMainCategoryRepository mainCategoryRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _mainCategoryRepository = mainCategoryRepository;
        }

        public async Task<int> HandleAsync(CreateBookSubCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var mainCategory = await _mainCategoryRepository.GetByIdAsync(command.BookMainCategoryId, cancellationToken);

            if (mainCategory is null)
                throw new NotFoundException($"'{command.BookMainCategoryId}' kimliğine sahip ana kategori bulunamadı.");

            bool slugExists = await _repository.ExistsBySlugAsync(command.BookMainCategoryId, command.Slug, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' Slug değerine sahip bir alt kategori zaten var.");

            var category = new BookSubCategory(command.BookMainCategoryId, command.Name, command.Slug);
            _repository.Add(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return category.Id;

        }


    }
}
