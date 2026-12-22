using Services.MailParserService;
using Services.Repositories.Alerts;

namespace WebApp.Platform;

public static class AppServiceRegistration
{
    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IMailParserService, MailParserService>();
        services.AddSingleton<IAlertRepository, AlertRepository>();
    }
}
