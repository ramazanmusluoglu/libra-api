using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BookSubCategories.GetById
{
    public sealed class GetBookSubCategoryByIdHandler
    {
        private readonly IBookSubCategoryRepository _repository;
        private readonly IValidator<GetBookSubCategoryByIdQuery> _validator;

        public GetBookSubCategoryByIdHandler(IBookSubCategoryRepository repository, IValidator<GetBookSubCategoryByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<GetBookSubCategoryByIdResult> HandleAsync(GetBookSubCategoryByIdQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            var category = await _repository.GetByIdAsync(query.Id, cancellationToken);

            if (category == null)
                throw new NotFoundException($"'{query.Id}' Kimliğine sahip alt kategori bulunamadı.");

            return new GetBookSubCategoryByIdResult(category.Id,
                category.Name,
                category.Slug,
                category.CreatedAtUtc,
                category.UpdatedAtUtc,
                category.BookMainCategoryId,
                category.BookMainCategory.Name);

        }

    }
}
