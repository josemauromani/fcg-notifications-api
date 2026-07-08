namespace FCG.Notifications.Application.DTOs;

public record EmailMessage(string To, string Subject, string Body);
