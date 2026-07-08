using FCG.Contracts;
using FCG.Notifications.Application.DTOs;
using FCG.Notifications.Application.Interfaces;
using FCG.Notifications.Application.Services;
using Moq;

namespace FCG.Notifications.UnitTests;

public class NotificationServiceTests
{
    private readonly Mock<IEmailSender> _emailSender = new();
    private readonly NotificationService _service;

    public NotificationServiceTests()
    {
        _service = new NotificationService(_emailSender.Object);
    }

    [Fact]
    public async Task SendWelcomeEmail_ShouldSendEmailToNewUser()
    {
        var userCreated = new UserCreatedEvent(
            Guid.NewGuid(), "José Mauro", "jose@fiap.com.br", DateTime.UtcNow);

        await _service.SendWelcomeEmailAsync(userCreated);

        _emailSender.Verify(sender => sender.SendAsync(
            It.Is<EmailMessage>(message => message.To == "jose@fiap.com.br"
                && message.Subject.Contains("Bem-vindo")
                && message.Body.Contains("José Mauro")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SendPurchaseConfirmation_WhenPaymentApproved_ShouldSendEmail()
    {
        var payment = new PaymentProcessedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "jose@fiap.com.br",
            Guid.NewGuid(), "Enigma do Código", 70m,
            PaymentStatus.Approved, null, DateTime.UtcNow);

        await _service.SendPurchaseConfirmationAsync(payment);

        _emailSender.Verify(sender => sender.SendAsync(
            It.Is<EmailMessage>(message => message.To == "jose@fiap.com.br"
                && message.Subject.Contains("Enigma do Código")
                && message.Body.Contains(payment.OrderId.ToString())),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SendPurchaseConfirmation_WhenPaymentRejected_ShouldNotSendEmail()
    {
        var payment = new PaymentProcessedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "jose@fiap.com.br",
            Guid.NewGuid(), "Enigma do Código", 700m,
            PaymentStatus.Rejected, "Valor acima do limite.", DateTime.UtcNow);

        await _service.SendPurchaseConfirmationAsync(payment);

        _emailSender.Verify(sender => sender.SendAsync(
            It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
