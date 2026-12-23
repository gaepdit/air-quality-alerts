using Services.Repositories.Alerts;
using Services.Repositories.DevRepositories;
using Services.Repositories.MailRetrieval;

namespace Daemon.AppConfig;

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

        builder.Services.AddSingleton<IAlertRepository, AlertRepository>();
        builder.Services.AddSingleton<IRetrievalRepository, RetrievalRepository>();
    }
}
