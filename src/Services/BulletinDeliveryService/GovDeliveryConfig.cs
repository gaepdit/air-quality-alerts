using JetBrains.Annotations;

namespace Services.BulletinDeliveryService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GovDeliveryConfig
{
    public string? HostAddress { get; set; }
    public string? AccountCode { get; set; }
    public string? BasicAuth { get; set; }
}
