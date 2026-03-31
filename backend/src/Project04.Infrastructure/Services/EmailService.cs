using Microsoft.Extensions.Logging;
using Project04.Application.Common.Interfaces;

namespace Project04.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string resetToken)
    {
        // TODO: Implement with actual email provider (SendGrid, SMTP, etc.)
        _logger.LogInformation("Password reset email sent to {Email} with token {Token}", toEmail, resetToken);
        return Task.CompletedTask;
    }

    public Task SendWelcomeEmailAsync(string toEmail, string fullName)
    {
        _logger.LogInformation("Welcome email sent to {Email} for {Name}", toEmail, fullName);
        return Task.CompletedTask;
    }
}
