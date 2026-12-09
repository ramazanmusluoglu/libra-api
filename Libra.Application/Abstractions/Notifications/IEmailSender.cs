namespace Libra.Application.Abstractions.Notifications
{
    public interface IEmailSender
    {
        Task SendEmailVerificationAsync(
            string recipientEmail,
            string verificationToken,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken);

        Task SendPasswordResetAsync(
            string recipientEmail,
            string resetToken,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken);
    }
}
