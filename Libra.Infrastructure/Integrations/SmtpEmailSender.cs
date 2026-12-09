using Libra.Application.Abstractions.Notifications;
using Libra.Infrastructure.Integrations.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;

namespace Libra.Infrastructure.Integrations
{
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly SmtpOptions _options;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public Task SendEmailVerificationAsync(
            string recipientEmail,
            string verificationToken,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken)
        {
            string encodedToken = WebUtility.HtmlEncode(verificationToken);

            string textBody =
                $"""
                Libra hesabınızı doğrulamak için aşağıdaki tokenı kullanın:

                {verificationToken}

                Son kullanım zamanı (UTC): {expiresAtUtc.UtcDateTime:u}
                """;

            string htmlBody =
                $"""
                <h2>Libra e-posta doğrulama</h2>
                <p>Hesabınızı doğrulamak için aşağıdaki tokenı kullanın:</p>
                <p><strong>{encodedToken}</strong></p>
                <p>Son kullanım zamanı (UTC): {expiresAtUtc.UtcDateTime:u}</p>
                """;

            return SendAsync(
                recipientEmail,
                "Libra e-posta doğrulama",
                textBody,
                htmlBody,
                cancellationToken);
        }

        public Task SendPasswordResetAsync(
            string recipientEmail,
            string resetToken,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken)
        {
            string encodedToken = WebUtility.HtmlEncode(resetToken);

            string textBody =
                $"""
                Libra parolanızı sıfırlamak için aşağıdaki tokenı kullanın:

                {resetToken}

                Son kullanım zamanı (UTC): {expiresAtUtc.UtcDateTime:u}

                Bu işlemi siz istemediyseniz e-postayı dikkate almayın.
                """;

            string htmlBody =
                $"""
                <h2>Libra parola sıfırlama</h2>
                <p>Parolanızı sıfırlamak için aşağıdaki tokenı kullanın:</p>
                <p><strong>{encodedToken}</strong></p>
                <p>Son kullanım zamanı (UTC): {expiresAtUtc.UtcDateTime:u}</p>
                <p>Bu işlemi siz istemediyseniz e-postayı dikkate almayın.</p>
                """;

            return SendAsync(
                recipientEmail,
                "Libra parola sıfırlama",
                textBody,
                htmlBody,
                cancellationToken);
        }

        private async Task SendAsync(
            string recipientEmail,
            string subject,
            string textBody,
            string htmlBody,
            CancellationToken cancellationToken)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));

            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                TextBody = textBody,
                HtmlBody = htmlBody
            }.ToMessageBody();

            using var client = new SmtpClient
            {
                Timeout = 30_000
            };

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                SecureSocketOptions.StartTls,
                cancellationToken);

            await client.AuthenticateAsync(
                _options.Username,
                _options.Password,
                cancellationToken);

            await client.SendAsync(new SmtpSendRequest(message), cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation(
                "E-posta başarıyla gönderildi. Recipient: {RecipientEmail}, Subject: {Subject}",
                recipientEmail,
                subject);
        }
    }
}
