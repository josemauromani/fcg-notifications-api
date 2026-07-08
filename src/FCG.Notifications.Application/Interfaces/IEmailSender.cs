using FCG.Notifications.Application.DTOs;

namespace FCG.Notifications.Application.Interfaces;

/// <summary>
/// Envio de e-mails. Na Fase 2 o envio é simulado com log no console
/// (ConsoleEmailSender); em produção seria um provedor real (SMTP, SES...).
/// </summary>
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
