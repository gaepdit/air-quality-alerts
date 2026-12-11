using JetBrains.Annotations;
using Microsoft.Extensions.Options;

namespace Services.MessageDeliveryService;

public interface IMessageDeliveryService
{
    Task<bool> DeliverMessageAsync(OutgoingMessage message, CancellationToken token);
}

public class MessageDeliveryService(IOptions<GovDeliveryConfig> govDeliveryOptions) : IMessageDeliveryService
{
    private readonly GovDeliveryConfig _graph = govDeliveryOptions.Value;

    public Task<bool> DeliverMessageAsync(OutgoingMessage message, CancellationToken token)
    {
        // TODO: Send the message.
        return Task.FromResult(true);
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GovDeliveryConfig(
    string HostAddress,
    string AccountCode,
    string BasicAuth
);
