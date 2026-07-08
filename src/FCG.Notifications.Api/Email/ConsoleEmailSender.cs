using FCG.Notifications.Application.DTOs;
using FCG.Notifications.Application.Interfaces;

namespace FCG.Notifications.Api.Email;

/// <summary>
/// "Envia" e-mails logando no console — requisito da Fase 2 (envio simulado).
/// </summary>
public class ConsoleEmailSender : IEmailSender
{
    private readonly ILogger<ConsoleEmailSender> _logger;

    public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("📧 [EMAIL SIMULADO] Para: {To} | Assunto: {Subject} | {Body}",
            message.To, message.Subject, message.Body);
        return Task.CompletedTask;
    }
}
