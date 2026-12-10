using Microsoft.Extensions.DependencyInjection;
using Services.MailParserService;

namespace Services;

public static class AppServiceRegistration
{
    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IMailParserService, MailParserService.MailParserService>();
    }
}
