using Services.MailParserService;

namespace WebApp.Platform;

public static class AppServiceRegistration
{
    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IMailParserService, MailParserService>();
    }
}
