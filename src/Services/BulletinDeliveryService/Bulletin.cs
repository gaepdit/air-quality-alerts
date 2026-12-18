using JetBrains.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace Services.BulletinDeliveryService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record Bulletin
{
    public Guid AlertId { get; internal set; }
    public Pollutant? Pollutant { get; init; }
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public string[] Topics { get; init; } = [];

    public string AsApiXmlString()
    {
        if (Body is null || Subject is null || Topics.Length == 0) return string.Empty;

        const string type = nameof(type);
        const string boolean = nameof(boolean);
        const string array = nameof(array);
        const string falseString = "false";

        var bulletin =
            new XElement("bulletin",
                new XElement("subject", Subject),
                new XElement("body", new XCData(Body)),
                new XElement("publish_rss", new XAttribute(type, boolean), falseString),
                new XElement("open_tracking", new XAttribute(type, boolean), falseString),
                new XElement("click_tracking", new XAttribute(type, boolean), falseString),
                new XElement("share_content_enabled", new XAttribute(type, boolean), falseString),
                new XElement("topics", new XAttribute(type, array),
                    Topics.Select(tc => new XElement("topic", new XElement("code", tc)))
                )
            );

        return bulletin.ToString(SaveOptions.DisableFormatting);
    }
}

[SuppressMessage("ReSharper", "InconsistentNaming")]
public enum Pollutant
{
    [Display(Name = "particulate matter")] PM,
    [Display(Name = "ozone")] O3,
    [Display(Name = "sulfur dioxide")] SO2,
}
