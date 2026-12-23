using Services.Repositories.Alerts;
using Services.Repositories.DevRepositories;
using Services.Repositories.MailRetrieval;

namespace WebApp.AppConfig;

public static class RepositoryConfig
{
    public static void AddRepositories(this IHostApplicationBuilder builder)
    {
        if (builder.Configuration.GetValue<bool>("DevMode"))
        {
            builder.Services.AddSingleton<IAlertRepository, DevAlertRepository>();
            builder.Services.AddSingleton<IRetrievalRepository, DevRetrievalRepository>();
            return;
        }

        builder.Services.AddScoped<IAlertRepository, AlertRepository>();
        builder.Services.AddScoped<IRetrievalRepository, RetrievalRepository>();
    }
}
