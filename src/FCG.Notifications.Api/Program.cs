using FCG.Notifications.Api.Consumers;
using FCG.Notifications.Api.Email;
using FCG.Notifications.Api.Messaging;
using FCG.Notifications.Application.Interfaces;
using FCG.Notifications.Application.Services;
using MassTransit;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando o microsserviço de Notificações (FCG.Notifications.Api)");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration));

    builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();
    builder.Services.AddScoped<NotificationService>();

    // Mensageria (RabbitMQ via MassTransit): consome UserCreatedEvent (boas-vindas)
    // e PaymentProcessedEvent (confirmação de compra)
    var rabbitSection = builder.Configuration.GetSection(RabbitMqSettings.SectionName);
    builder.Services.Configure<RabbitMqSettings>(rabbitSection);
    var rabbitSettings = rabbitSection.Get<RabbitMqSettings>() ?? new RabbitMqSettings();

    builder.Services.AddMassTransit(bus =>
    {
        bus.SetEndpointNameFormatter(
            new KebabCaseEndpointNameFormatter(rabbitSettings.EndpointPrefix, includeNamespace: false));
        bus.AddConsumer<UserCreatedEventConsumer>();
        bus.AddConsumer<PaymentProcessedEventConsumer>();

        bus.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(rabbitSettings.Host, rabbitSettings.Port, rabbitSettings.VirtualHost, host =>
            {
                host.Username(rabbitSettings.Username);
                host.Password(rabbitSettings.Password);
            });

            cfg.UseMessageRetry(retry => retry.Intervals(
                TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15)));

            cfg.ConfigureEndpoints(context);
        });
    });

    builder.Services.AddHealthChecks();

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "O microsserviço de Notificações encerrou inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}
