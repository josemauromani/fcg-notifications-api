using FCG.Contracts;
using FCG.Notifications.Application.Services;
using MassTransit;

namespace FCG.Notifications.Api.Consumers;

public class UserCreatedEventConsumer : IConsumer<UserCreatedEvent>
{
    private readonly NotificationService _notifications;
    private readonly ILogger<UserCreatedEventConsumer> _logger;

    public UserCreatedEventConsumer(NotificationService notifications, ILogger<UserCreatedEventConsumer> logger)
    {
        _notifications = notifications;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserCreatedEvent> context)
    {
        _logger.LogInformation("UserCreatedEvent recebido para o usuário {UserId}", context.Message.UserId);
        await _notifications.SendWelcomeEmailAsync(context.Message, context.CancellationToken);
    }
}
