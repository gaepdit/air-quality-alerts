using JetBrains.Annotations;

namespace Services.MailRetrievalService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GraphMailConfig
{
    public string? TenantId { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? MailboxId { get; set; }
    public int? EmailCheckFrequency { get; set; }
    public int? PageSize { get; set; }
}
