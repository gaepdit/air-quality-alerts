using Daemon;
using Daemon.Config;

var builder = Host.CreateApplicationBuilder(args);
builder.AddKeyVault();

builder.Services.AddWindowsService();
builder.Services.AddHostedService<WorkerBackgroundService>();

var host = builder.Build();
await host.RunAsync();
