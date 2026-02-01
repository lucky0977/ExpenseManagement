using ExpenseManagement.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace ExpenseManagement.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendPasswordResetEmail(string toEmail, string token)
        {
            var from = _configuration["Email:From"]
                ?? throw new Exception("Email:From not configured");

            var smtpHost = _configuration["Email:SmtpHost"]
                ?? throw new Exception("Email:SmtpHost not configured");

            var smtpPortValue = _configuration["Email:SmtpPort"]
                ?? throw new Exception("Email:SmtpPort not configured");

            var username = _configuration["Email:Username"]
                ?? throw new Exception("Email:Username not configured");

            var password = _configuration["Email:Password"]
                ?? throw new Exception("Email:Password not configured");

            var smtpPort = int.Parse(smtpPortValue);

            var resetUrl =
                $"{_configuration["Frontend:ResetPasswordUrl"]}?token={token}";

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var message = new MailMessage(
                from,
                toEmail,
                "Reset your password",
                $"Click here to reset your password: {resetUrl}"
            );

            await client.SendMailAsync(message);
        }
    }
}
