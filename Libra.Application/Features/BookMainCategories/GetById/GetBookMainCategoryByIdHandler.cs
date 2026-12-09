using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookMainCategories.GetById
{
    public sealed class GetBookMainCategoryByIdHandler
    {
        private readonly IBookMainCategoryRepository _repository;
        private readonly IValidator<GetBookMainCategoryByIdQuery> _validator;

        public GetBookMainCategoryByIdHandler(IBookMainCategoryRepository repository, IValidator<GetBookMainCategoryByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<GetBookMainCategoryByIdResult> HandleAsync(GetBookMainCategoryByIdQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            var category = await _repository.GetByIdAsync(query.Id, cancellationToken);

            if (category is null)
            {
                throw new NotFoundException($"{query.Id} kimliğine sahip ana kategori bulunamadı.");
            }

            return new GetBookMainCategoryByIdResult(category.Id, category.Name, category.Slug, category.CreatedAtUtc, category.UpdatedAtUtc);
        }
    }
}