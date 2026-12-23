using Daemon.AppConfig;
using Daemon.HostedServices;
using Services.BulletinDeliveryService;
using Services.MailParserService;
using Services.MailProcessorService;
using Services.MailRetrievalService;
using Services.NotificationService;
using Services.Queue;
using Services.Repositories;
using Services.Repositories.Alerts;

var builder = Host.CreateApplicationBuilder(args);

// Configure application
builder.LoadAppSettings();
builder.Services.AddWindowsService(opts => opts.ServiceName = "Air Quality Alerts Notification Service");

// Register hosted/background services
builder.Services
    .AddHostedService<WorkerBackgroundService>()
    .AddHostedService<QueueBackgroundService>()
    .AddSingleton<IBackgroundTaskQueue>(_ =>
    {
        var queueCapacity = builder.Configuration.GetValue<int?>("QueueCapacity") ?? 100;
        return new BackgroundTaskQueue(queueCapacity);
    });

// Register AQA services
builder.Services
    .AddNamedHttpClient()
    .AddSingleton<IMailRetrievalService, MailRetrievalService>()
    .AddSingleton<IMailProcessorService, MailProcessorService>()
    .AddSingleton<IMailParserService, MailParserService>()
    .AddSingleton<IBulletinDeliveryService, BulletinDeliveryService>()
    .AddSingleton<INotificationService, NotificationService>()
    .AddSingleton<IAlertManager, AlertManager>();

// Register DB/repositories
builder.AddDatabase();
builder.AddRepositories();

// Build and run
var host = builder.Build();
await host.RunAsync();
