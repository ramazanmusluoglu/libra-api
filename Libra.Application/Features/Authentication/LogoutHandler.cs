using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authentication
{
    public sealed class LogoutHandler
    {
        private readonly IRefreshSessionRepository _sessionRepository;
        private readonly IRefreshTokenProvider _refreshTokenProvider;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<LogoutCommand> _validator;

        public LogoutHandler(
            IRefreshSessionRepository sessionRepository,
            IRefreshTokenProvider refreshTokenProvider,
            IUnitOfWork unitOfWork,
            IValidator<LogoutCommand> validator)
        {
            _sessionRepository = sessionRepository;
            _refreshTokenProvider = refreshTokenProvider;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(LogoutCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string tokenHash = _refreshTokenProvider.ComputeHash(command.RefreshToken);

            var session = await _sessionRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            // Logout işlemini idempotent yaptım
            if (session is null || session.RevokedAtUtc is not null)
                return;

            session.Revoke(DateTimeOffset.UtcNow, reason: "Kullanıcı çıkış yaptı.");

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrentUpdateException)
            {
                // Oturum başka bir istek tarafından zaten iptal edildi.
            }
        }
    }
}
