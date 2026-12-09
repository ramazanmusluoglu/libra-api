using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookMainCategories.Delete
{
    public sealed class DeleteBookMainCategoryHandler
    {
        private readonly IBookMainCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<DeleteBookMainCategoryCommand> _validator;
        private readonly IBookSubCategoryRepository _subCategoryRepository;

        public DeleteBookMainCategoryHandler(
            IBookMainCategoryRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<DeleteBookMainCategoryCommand> validator,
            IBookSubCategoryRepository subCategoryRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _subCategoryRepository = subCategoryRepository;
        }

        public async Task HandleAsync(DeleteBookMainCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var category = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (category is null)
            {
                throw new NotFoundException($"{command.Id} kimliğine sahip ana kategori bulunamadı.");
            }

            bool hasSubCategories = await _subCategoryRepository.AnyByBookMainCategoryIdAsync(command.Id, cancellationToken);

            if (hasSubCategories)
                throw new ConflictException("Bu Ana Kategoriye Bağlı Alt Kategoriler Bulunduğundan Bu Ana Kategori Silinemez.");

            _repository.Remove(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
