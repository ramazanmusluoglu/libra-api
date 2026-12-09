using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Notifications;
using Libra.Application.Abstractions.Persistence;
using Libra.Domain.Entities;

namespace Libra.Application.Features.Authentication
{
    public sealed class RegisterHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEmailVerificationTokenProvider _emailVerificationTokenProvider;
        private readonly IEmailVerificationTokenRepository _emailVerificationTokenRepository;
        private readonly IEmailSender _emailSender;

        public RegisterHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IEmailVerificationTokenProvider emailVerificationTokenProvider,
            IEmailVerificationTokenRepository emailVerificationTokenRepository,
            IEmailSender emailSender)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _emailVerificationTokenProvider = emailVerificationTokenProvider;
            _emailVerificationTokenRepository = emailVerificationTokenRepository;
            _emailSender = emailSender;
        }

        public async Task<int> HandleAsync(RegisterCommand command, CancellationToken cancellationToken)
        {
            string passwordHash = _passwordHasher.Hash(command.Password);

            var user = new User(
                command.FirstName,
                command.LastName,
                command.Email,
                passwordHash);

            var verificationToken = _emailVerificationTokenProvider.Create();

            var tokenEntity = new EmailVerificationToken(user, verificationToken.TokenHash, verificationToken.ExpiresAtUtc);

            _userRepository.Add(user);
            _emailVerificationTokenRepository.Add(tokenEntity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _emailSender.SendEmailVerificationAsync(
                user.Email,
                verificationToken.Token,
                verificationToken.ExpiresAtUtc,
                cancellationToken);

            return user.Id;
        }
    }
}
