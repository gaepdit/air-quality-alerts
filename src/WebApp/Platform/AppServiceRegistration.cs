using Services.MailParserService;
using Services.Repositories;
using Services.Repositories.Alerts;

namespace WebApp.Platform;

public static class AppServiceRegistration
{
    public static void RegisterServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddScoped<IMailParserService, MailParserService>();
        builder.ConfigureRepositories();
    }
}
