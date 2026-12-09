using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Notifications;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authentication
{
    public sealed class ForgotPasswordHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordResetTokenRepository _tokenRepository;
        private readonly IPasswordResetTokenProvider _tokenProvider;
        private readonly IEmailSender _emailSender;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ForgotPasswordCommand> _validator;

        public ForgotPasswordHandler(
            IUserRepository userRepository,
            IPasswordResetTokenRepository tokenRepository,
            IPasswordResetTokenProvider tokenProvider,
            IEmailSender emailSender,
            IUnitOfWork unitOfWork,
            IValidator<ForgotPasswordCommand> validator)
        {
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
            _tokenProvider = tokenProvider;
            _emailSender = emailSender;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(ForgotPasswordCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string normalizedEmail = command.Email.Trim().ToUpperInvariant();

            var user = await _userRepository.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);

            // Hesabın varlığını, aktiflik veya doğrulama
            // durumunu dışarıya belli etme.
            if (user is null || !user.IsActive || !user.IsEmailVerified)
            {
                return;
            }

            DateTimeOffset now = DateTimeOffset.UtcNow;

            var activeTokens = await _tokenRepository.GetActiveByUserIdAsync(user.Id, now, cancellationToken);

            foreach (var activeToken in activeTokens)
            {
                activeToken.Revoke(now);
            }

            var newToken = _tokenProvider.Create();

            var tokenEntity = new PasswordResetToken(
                user.Id,
                newToken.TokenHash,
                newToken.ExpiresAtUtc);

            _tokenRepository.Add(tokenEntity);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrentUpdateException)
            {
                // Başka bir istek tokenı değiştirdi. Kaydedilmeyen tokenı gönderme.
                return;
            }

            await _emailSender.SendPasswordResetAsync(
                user.Email,
                newToken.Token,
                newToken.ExpiresAtUtc,
                cancellationToken);
        }
    }
}
