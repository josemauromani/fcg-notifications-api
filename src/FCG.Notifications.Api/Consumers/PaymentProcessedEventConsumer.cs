using FCG.Contracts;
using FCG.Notifications.Application.Services;
using MassTransit;

namespace FCG.Notifications.Api.Consumers;

public class PaymentProcessedEventConsumer : IConsumer<PaymentProcessedEvent>
{
    private readonly NotificationService _notifications;
    private readonly ILogger<PaymentProcessedEventConsumer> _logger;

    public PaymentProcessedEventConsumer(NotificationService notifications, ILogger<PaymentProcessedEventConsumer> logger)
    {
        _notifications = notifications;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
    {
        _logger.LogInformation("PaymentProcessedEvent recebido para o pedido {OrderId} com status {Status}",
            context.Message.OrderId, context.Message.Status);
        await _notifications.SendPurchaseConfirmationAsync(context.Message, context.CancellationToken);
    }
}
