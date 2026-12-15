using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Services.MessageDeliveryService;
using Services.Utilities;
using System.Net.Http.Headers;

namespace Daemon.AppConfig;

public static class HttpClientConfiguration
{
    public static void ConfigureHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient(nameof(MessageDeliveryService.MessageDeliveryHttpClient), (serviceProvider, client) =>
            {
                var config = serviceProvider.GetRequiredService<IOptions<GovDeliveryConfig>>().Value;
                Guard.NotNull(config.HostAddress);
                Guard.NotNull(config.AccountCode);
                Guard.NotNull(config.BasicAuth);

                client.BaseAddress = ApiUtilities.UrlCombine(config.HostAddress, config.AccountCode, true);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", config.BasicAuth);
            })
            .AddStandardResilienceHandler().Configure(options =>
            {
                options.Retry.BackoffType = DelayBackoffType.Exponential;
                options.Retry.MaxRetryAttempts = 3;
            });
    }
}
