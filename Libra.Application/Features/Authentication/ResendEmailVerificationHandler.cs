using FluentValidation;
using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Notifications;
using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authentication
{
    public sealed class ResendEmailVerificationHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailVerificationTokenRepository _tokenRepository;
        private readonly IEmailVerificationTokenProvider _tokenProvider;
        private readonly IEmailSender _emailSender;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ResendEmailVerificationCommand> _validator;

        public ResendEmailVerificationHandler(
            IUserRepository userRepository,
            IEmailVerificationTokenRepository tokenRepository,
            IEmailVerificationTokenProvider tokenProvider,
            IEmailSender emailSender,
            IUnitOfWork unitOfWork,
            IValidator<ResendEmailVerificationCommand> validator)
        {
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
            _tokenProvider = tokenProvider;
            _emailSender = emailSender;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(ResendEmailVerificationCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            string normalizedEmail = command.Email.Trim().ToUpperInvariant();

            var user = await _userRepository.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);

            // Kullanıcının varlığını veya doğrulama durumunu
            // dışarıya belli etme.
            if (user is null || user.IsEmailVerified)
                return;

            DateTimeOffset now = DateTimeOffset.UtcNow;

            var activeTokens = await _tokenRepository.GetActiveByUserIdAsync(user.Id, now, cancellationToken);

            foreach (var activeToken in activeTokens)
            {
                activeToken.Revoke(now);
            }

            var newToken = _tokenProvider.Create();

            var tokenEntity = new EmailVerificationToken(
                user.Id,
                newToken.TokenHash,
                newToken.ExpiresAtUtc);

            _tokenRepository.Add(tokenEntity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _emailSender.SendEmailVerificationAsync(
                user.Email,
                newToken.Token,
                newToken.ExpiresAtUtc,
                cancellationToken);
        }
    }
}
