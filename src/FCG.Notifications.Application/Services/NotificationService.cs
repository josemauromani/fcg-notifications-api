using FCG.Contracts;
using FCG.Notifications.Application.DTOs;
using FCG.Notifications.Application.Interfaces;

namespace FCG.Notifications.Application.Services;

public class NotificationService
{
    private readonly IEmailSender _emailSender;

    public NotificationService(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public Task SendWelcomeEmailAsync(UserCreatedEvent userCreated, CancellationToken cancellationToken = default) =>
        _emailSender.SendAsync(new EmailMessage(
            userCreated.Email,
            "Bem-vindo à FIAP Cloud Games!",
            $"Olá, {userCreated.Name}! Sua conta foi criada com sucesso. " +
            "Explore o catálogo e boas jogatinas!"), cancellationToken);

    public Task SendPurchaseConfirmationAsync(PaymentProcessedEvent payment, CancellationToken cancellationToken = default)
    {
        if (payment.Status != PaymentStatus.Approved)
        {
            return Task.CompletedTask;
        }

        return _emailSender.SendAsync(new EmailMessage(
            payment.UserEmail,
            $"Compra confirmada: {payment.GameTitle}",
            $"Seu pagamento de R$ {payment.Price:F2} foi aprovado e o jogo " +
            $"'{payment.GameTitle}' já está disponível na sua biblioteca. Pedido: {payment.OrderId}."), cancellationToken);
    }
}
