using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.Authentication
{
    public sealed class VerifyEmailHandler
    {
        private readonly IEmailVerificationTokenProvider _tokenProvider;

        private readonly IEmailVerificationTokenRepository _tokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<VerifyEmailCommand> _validator;

        public VerifyEmailHandler(
            IEmailVerificationTokenProvider tokenProvider,
            IEmailVerificationTokenRepository tokenRepository,
            IUnitOfWork unitOfWork,
            IValidator<VerifyEmailCommand> validator)
        {
            _tokenProvider = tokenProvider;
            _tokenRepository = tokenRepository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(VerifyEmailCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string tokenHash = _tokenProvider.ComputeHash(command.Token);

            var token = await _tokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            if (token is null)
            {
                throw new InvalidTokenException("E-posta doğrulama tokenı geçersiz.");
            }

            // Aynı doğrulama isteğinin tekrar gönderilmesini güvenli ve idempotent hâle getirir.
            if (token.User.IsEmailVerified)
                return;

            DateTimeOffset now = DateTimeOffset.UtcNow;

            if (!token.IsActive(now))
            {
                throw new InvalidTokenException("E-posta doğrulama tokenı geçersiz veya süresi dolmuş.");
            }

            token.User.VerifyEmail(now);
            token.MarkAsUsed(now);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);
        }
    }
}
