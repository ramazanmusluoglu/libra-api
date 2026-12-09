using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Users
{
    public sealed class GetUserByIdHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IValidator<GetUserByIdQuery> _validator;

        public GetUserByIdHandler(
            IUserRepository userRepository,
            IValidator<GetUserByIdQuery> validator)
        {
            _userRepository = userRepository;
            _validator = validator;
        }

        public async Task<GetUserByIdResult> HandleAsync(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            var user = await _userRepository.GetById(query.Id, cancellationToken);

            if (user == null)
                throw new NotFoundException($"'{query.Id}' Kimliğine sahip kullanıcı bulunamadı.");

            return new GetUserByIdResult(
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role);

        }
    }
}
