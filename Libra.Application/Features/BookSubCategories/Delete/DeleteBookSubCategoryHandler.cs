using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookSubCategories.Delete
{
    public sealed class DeleteBookSubCategoryHandler
    {
        private readonly IBookSubCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<DeleteBookSubCategoryCommand> _validator;

        public DeleteBookSubCategoryHandler(IBookSubCategoryRepository repository, IUnitOfWork unitOfWork, IValidator<DeleteBookSubCategoryCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(DeleteBookSubCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var subCategory = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (subCategory is null)
                throw new NotFoundException($"{command.Id} kimliğine sahip alt kategori bulunamadı.");

            _repository.Remove(subCategory);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

    }
}
