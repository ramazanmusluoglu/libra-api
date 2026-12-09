using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookMainCategories.Update
{
    public sealed class UpdateBookMainCategoryHandler
    {
        private readonly IBookMainCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateBookMainCategoryCommand> _validator;

        public UpdateBookMainCategoryHandler(IBookMainCategoryRepository repository, IUnitOfWork unitOfWork, IValidator<UpdateBookMainCategoryCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(UpdateBookMainCategoryCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var category = await _repository.GetByIdAsync(command.Id, cancellationToken);

            if (category is null)
                throw new NotFoundException($"{command.Id} kimliğine sahip ana kategori bulunamadı.");


            bool slugExists = await _repository.ExistsBySlugExceptIdAsync(command.Slug, command.Id, cancellationToken);

            if (slugExists)
                throw new ConflictException($"'{command.Slug}' slug değerine sahip başka bir ana kategori zaten var.");


            category.Update(command.Name, command.Slug); // burada ayrıca _repository.Update(category); çağırmadım. çünkü getbyidasync ile gelen entityi ef core zaten takip ediyor.

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
