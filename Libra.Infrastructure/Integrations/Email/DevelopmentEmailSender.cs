using Libra.Application.Abstractions.Notifications;
using Microsoft.Extensions.Logging;

namespace Libra.Infrastructure.Integrations.Email
{
    public sealed class DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger) : IEmailSender
    {
        public Task SendEmailVerificationAsync(
            string recipientEmail,
            string verificationToken,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken)
        {
            logger.LogWarning(
                """
                DEVELOPMENT EMAIL
                Recipient: {RecipientEmail}
                Verification token: {VerificationToken}
                Expires at UTC: {ExpiresAtUtc}
                """,
                recipientEmail,
                verificationToken,
                expiresAtUtc);

            return Task.CompletedTask;
        }

        public Task SendPasswordResetAsync(
    string recipientEmail,
    string resetToken,
    DateTimeOffset expiresAtUtc,
    CancellationToken cancellationToken)
        {
            logger.LogWarning(
                """
        DEVELOPMENT PASSWORD RESET EMAIL
        Recipient: {RecipientEmail}
        Reset token: {ResetToken}
        Expires at UTC: {ExpiresAtUtc}
        """,
                recipientEmail,
                resetToken,
                expiresAtUtc);

            return Task.CompletedTask;
        }
    }
}
