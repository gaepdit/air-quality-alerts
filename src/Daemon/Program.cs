using Daemon.AppConfig;
using Daemon.HostedServices;
using Services.BulletinDeliveryService;
using Services.MailParserService;
using Services.MailProcessorService;
using Services.MailRetrievalService;
using Services.NotificationService;
using Services.Queue;
using Services.Repositories.Alerts;
using Services.Repositories.MailRetrieval;

var builder = Host.CreateApplicationBuilder(args);

// Configure basic settings
builder.LoadAppSettings();
builder.Services.AddWindowsService(opts => opts.ServiceName = "Air Quality Alerts Notification Service");
builder.Services.ConfigureHttpClient();

// Register services
builder.Services.AddHostedService<WorkerBackgroundService>();
builder.Services.AddHostedService<QueueBackgroundService>();

builder.Services.AddSingleton<IBackgroundTaskQueue>(_ =>
{
    var queueCapacity = builder.Configuration.GetValue<int?>("QueueCapacity") ?? 100;
    return new BackgroundTaskQueue(queueCapacity);
});

builder.Services.AddSingleton<IMailRetrievalService, MailRetrievalService>();
builder.Services.AddSingleton<IMailProcessorService, MailProcessorService>();
builder.Services.AddSingleton<IMailParserService, MailParserService>();
builder.Services.AddSingleton<IBulletinDeliveryService, BulletinDeliveryService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<IRetrievalRepository, RetrievalRepository>();
builder.Services.AddSingleton<IAlertRepository, AlertRepository>();
builder.Services.AddSingleton<IAlertManager, AlertManager>();

// Build and run
var host = builder.Build();
await host.RunAsync();
