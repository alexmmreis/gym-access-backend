using GymAccessBackend.Core.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Utils;

namespace GymAccessBackend.Infrastructure.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly SmtpOptions _options;
        private readonly EmailSendingState _sendingState;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<SmtpOptions> options, EmailSendingState sendingState, ILogger<SmtpEmailService> logger)
        {
            _options = options.Value;
            _sendingState = sendingState;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, byte[] inlineImageBytes = null, string inlineImageContentId = null)
        {
            if (!_sendingState.Enabled)
            {
                _logger.LogWarning("Email sending is disabled; skipped email to {Recipient}", to);
                return true;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_options.FromName, _options.User));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;
                var builder = new BodyBuilder
                {
                    HtmlBody = body
                };

                if (inlineImageBytes != null && inlineImageBytes.Length > 0)
                {
                    var contentId = inlineImageContentId ?? MimeUtils.GenerateMessageId();
                    var image = builder.LinkedResources.Add("qrcode.png", inlineImageBytes);
                    image.ContentId = contentId;
                    image.ContentType.MediaType = "image";
                    image.ContentType.MediaSubtype = "png";
                    image.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);

                    if (inlineImageContentId == null)
                    {
                        builder.HtmlBody += $"<br/><img src='cid:{contentId}' alt='QR Code' />";
                    }
                }

                message.Body = builder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_options.User, _options.Password);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Recipient}", to);
                return false;
            }
        }
    }
}
