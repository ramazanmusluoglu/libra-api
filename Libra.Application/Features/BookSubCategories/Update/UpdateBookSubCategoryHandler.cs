using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookSubCategories.Update
{
    public sealed class UpdateBookSubCategoryHandler
    {
        private readonly IBookSubCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateBookSubCategoryCommand> _validator;
        private readonly IBookMainCategoryRepository _mainCategoryRepository;

        public UpdateBookSubCategoryHandler(
            IBookSubCategoryRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<UpdateBookSubCategoryCommand> validator,
            IBookMainCategoryRepository mainCategoryRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _mainCategoryRepository = mainCategoryRepository;
        }

        public async Task HandleAsync(UpdateBookSubCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var mainCategory = await _mainCategoryRepository.GetByIdAsync(command.BookMainCategoryId, cancellationToken);

            if (mainCategory is null)
                throw new NotFoundException($"{command.BookMainCategoryId} kimliğine sahip ana kategori bulunamadı.");

            var category = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (category is null)
                throw new NotFoundException($"{command.Id} kimliğine sahip alt kategori bulunamadı.");


            bool slugExists = await _repository.ExistsBySlugExceptIdAsync(command.BookMainCategoryId, command.Slug, command.Id, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' slug değerine sahip başka bir alt kategori zaten var.");


            category.Update(command.BookMainCategoryId, command.Name, command.Slug); // burada ayrıca _repository.Update(category); çağırmadım. çünkü getbyidasync ile gelen entityi ef core zaten takip ediyor.

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
