using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services.Repositories.Alerts;
using Services.Repositories.DevRepositories;
using Services.Repositories.MailRetrieval;

namespace Services.Repositories;

public static class RepositoryConfig
{
    public static void ConfigureRepositories(this IHostApplicationBuilder builder)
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
