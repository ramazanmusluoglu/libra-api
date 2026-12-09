using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authentication
{
    public sealed class LoginHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAccessTokenProvider _accessTokenProvider;
        private readonly IValidator<LoginCommand> _validator;
        private readonly IRefreshTokenProvider _refreshTokenProvider;
        private readonly IRefreshSessionRepository _refreshSessionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public LoginHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IAccessTokenProvider accessTokenProvider,
            IValidator<LoginCommand> validator,
            IRefreshTokenProvider refreshTokenProvider,
            IRefreshSessionRepository refreshSessionRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _accessTokenProvider = accessTokenProvider;
            _validator = validator;
            _refreshTokenProvider = refreshTokenProvider;
            _refreshSessionRepository = refreshSessionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResult> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string normalizedEmail = command.Email.Trim().ToUpperInvariant();

            var user = await _userRepository.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);

            if (user is null || !user.IsActive || !_passwordHasher.Verify(user.PasswordHash, command.Password))
            {
                throw new UnauthorizedException("E-posta veya parola hatalı.");
            }

            if (!user.IsEmailVerified)
            {
                throw new UnauthorizedException("Giriş yapmadan önce e-posta adresinizi doğrulamanız gerekiyor.");
            }

            var accessToken = _accessTokenProvider.Create(user);
            var refreshToken = _refreshTokenProvider.Create();

            var refreshSession = new RefreshSession(
                user.Id,
                refreshToken.TokenHash,
                refreshToken.ExpiresAtUtc,
                accessToken.Jti);

            _refreshSessionRepository.Add(refreshSession);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new LoginResult(
                accessToken.Token,
                accessToken.ExpiresAtUtc,
                refreshToken.Token,
                refreshToken.ExpiresAtUtc);

        }
    }
}
