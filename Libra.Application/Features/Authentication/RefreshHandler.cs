using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authentication
{
    public sealed class RefreshHandler
    {
        private readonly IRefreshSessionRepository _sessionRepository;
        private readonly IRefreshTokenProvider _refreshTokenProvider;
        private readonly IAccessTokenProvider _accessTokenProvider;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<RefreshCommand> _validator;

        public RefreshHandler(
            IRefreshSessionRepository sessionRepository,
            IRefreshTokenProvider refreshTokenProvider,
            IAccessTokenProvider accessTokenProvider,
            IUnitOfWork unitOfWork,
            IValidator<RefreshCommand> validator)
        {
            _sessionRepository = sessionRepository;
            _refreshTokenProvider = refreshTokenProvider;
            _accessTokenProvider = accessTokenProvider;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<RefreshResult> HandleAsync(RefreshCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string tokenHash = _refreshTokenProvider.ComputeHash(command.RefreshToken);

            var currentSession = await _sessionRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            DateTimeOffset now = DateTimeOffset.UtcNow;

            if (currentSession is null || currentSession.RevokedAtUtc is not null || currentSession.ExpiresAtUtc <= now || !currentSession.User.IsActive)
            {
                throw new UnauthorizedException(
                    "Refresh token geçersiz veya süresi dolmuş.");
            }

            var accessToken = _accessTokenProvider.Create(currentSession.User);

            var newRefreshToken = _refreshTokenProvider.Create();

            var newSession = new RefreshSession(
                currentSession.UserId,
                newRefreshToken.TokenHash,
                newRefreshToken.ExpiresAtUtc,
                accessToken.Jti);

            currentSession.Revoke(now, reason: "Refresh token yenilendi.");

            _sessionRepository.Add(newSession);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrentUpdateException)
            {
                throw new UnauthorizedException("Refresh token geçersiz veya süresi dolmuş.");
            }

            return new RefreshResult(
                accessToken.Token,
                accessToken.ExpiresAtUtc,
                newRefreshToken.Token,
                newRefreshToken.ExpiresAtUtc);
        }
    }
}
