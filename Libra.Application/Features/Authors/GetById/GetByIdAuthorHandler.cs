using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authors.GetById
{
    public sealed class GetByIdAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        private readonly IValidator<GetByIdAuthorQuery> _validator;

        public GetByIdAuthorHandler(
            IAuthorRepository repository,
            IValidator<GetByIdAuthorQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<GetByIdAuthorResult> HandleAsync(GetByIdAuthorQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            var author = await _repository.GetByIdAsync(query.Id, cancellationToken);
            if (author is null)
                throw new NotFoundException($"'{query.Id}' Kimliğine sahip yazar bulunamadı.");

            return new GetByIdAuthorResult(
                author.Name,
                author.Surname,
                author.Slug,
                author.Biography,
                author.CreatedAtUtc,
                author.UpdatedAtUtc);

        }

    }
}
