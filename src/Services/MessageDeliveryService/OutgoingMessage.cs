using JetBrains.Annotations;
using System.Xml.Linq;

namespace Services.MessageDeliveryService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record OutgoingMessage
{
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public string[] Topics { get; init; } = [];
    public bool AsDraft { get; init; }
    public string? InternetMessageId { get; init; }

    public string AsXmlString()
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
