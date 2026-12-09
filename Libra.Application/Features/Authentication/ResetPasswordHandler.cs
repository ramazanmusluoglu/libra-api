using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authentication
{
    public sealed class ResetPasswordHandler
    {
        private readonly IPasswordResetTokenProvider _tokenProvider;
        private readonly IPasswordResetTokenRepository _tokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IRefreshSessionRepository _sessionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ResetPasswordCommand> _validator;

        public ResetPasswordHandler(
            IPasswordResetTokenProvider tokenProvider,
            IPasswordResetTokenRepository tokenRepository,
            IPasswordHasher passwordHasher,
            IRefreshSessionRepository sessionRepository,
            IUnitOfWork unitOfWork,
            IValidator<ResetPasswordCommand> validator)
        {
            _tokenProvider = tokenProvider;
            _tokenRepository = tokenRepository;
            _passwordHasher = passwordHasher;
            _sessionRepository = sessionRepository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string tokenHash = _tokenProvider.ComputeHash(command.Token);

            var token = await _tokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            DateTimeOffset now = DateTimeOffset.UtcNow;

            if (token is null || !token.IsActive(now) || !token.User.IsActive)
            {
                throw new InvalidTokenException("Parola sıfırlama tokenı geçersiz veya süresi dolmuş.");
            }

            string newPasswordHash = _passwordHasher.Hash(command.NewPassword);

            token.User.ChangePassword(newPasswordHash);
            token.MarkAsUsed(now);

            // Kullanıcının diğer aktif parola sıfırlama
            // tokenlarını da geçersizleştir.
            var activeResetTokens = await _tokenRepository.GetActiveByUserIdAsync(token.UserId, now, cancellationToken);

            foreach (var activeToken in activeResetTokens)
            {
                if (activeToken.Id != token.Id)
                {
                    activeToken.Revoke(now);
                }
            }

            // Parola değiştiğinde bütün cihazlardaki
            // access ve refresh tokenlar geçersizleşir.
            var activeSessions =
                await _sessionRepository.GetActiveByUserIdAsync(
                    token.UserId,
                    now,
                    cancellationToken);

            foreach (var session in activeSessions)
            {
                session.Revoke(now, reason: "Parola sıfırlandı.");
            }

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrentUpdateException)
            {
                throw new InvalidTokenException("Parola sıfırlama tokenı geçersiz veya süresi dolmuş.");
            }
        }
    }
}
