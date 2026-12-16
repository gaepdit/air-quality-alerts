using Daemon.AppConfig;
using Daemon.HostedServices;
using Services.MailParserService;
using Services.MailProcessorService;
using Services.MailRetrievalService;
using Services.MessageDeliveryService;
using Services.NotificationService;
using Services.RepositoryService;
using Services.TaskQueue;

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
builder.Services.AddSingleton<IMessageDeliveryService, MessageDeliveryService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<IRepositoryService, RepositoryService>();

// Build and run
var host = builder.Build();
await host.RunAsync();
