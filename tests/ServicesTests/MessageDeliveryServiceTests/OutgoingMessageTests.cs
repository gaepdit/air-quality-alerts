using AwesomeAssertions;
using Services.MessageDeliveryService;

namespace ServicesTests.MessageDeliveryServiceTests;

[TestFixture]
public class OutgoingMessageTests
{
    [Test]
    public void AsXmlString_ParsedCorrectly()
    {
        // Arrange
        const string expected =
            "<bulletin>" +
            "<subject>Subject</subject>" +
            "<body><![CDATA[<p>Body with <em>formatting</em></p>]]></body>" +
            """<publish_rss type="boolean">false</publish_rss>""" +
            """<open_tracking type="boolean">false</open_tracking>""" +
            """<click_tracking type="boolean">false</click_tracking>""" +
            """<share_content_enabled type="boolean">false</share_content_enabled>""" +
            """<topics type="array">""" +
            "<topic><code>Topic1</code></topic>" +
            "<topic><code>Topic2</code></topic>" +
            "</topics>" +
            "</bulletin>";

        var message = new OutgoingMessage
        {
            Subject = "Subject",
            Body = "<p>Body with <em>formatting</em></p>",
            Topics = ["Topic1", "Topic2"],
        };

        // Act
        var result = message.AsXmlString();

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void AsXmlString_MissingSubject_ReturnsEmptyString()
    {
        var message = new OutgoingMessage
        {
            Body = "<p>Body with <em>formatting</em></p>",
            Topics = ["Topic1", "Topic2"],
        };

        // Act
        var result = message.AsXmlString();

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public void AsXmlString_MissingBody_ReturnsEmptyString()
    {
        var message = new OutgoingMessage
        {
            Subject = "Subject",
            Topics = ["Topic1", "Topic2"],
        };

        // Act
        var result = message.AsXmlString();

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public void AsXmlString_MissingTopics_ReturnsEmptyString()
    {
        var message = new OutgoingMessage
        {
            Subject = "Subject",
            Body = "<p>Body with <em>formatting</em></p>",
        };

        // Act
        var result = message.AsXmlString();

        // Assert
        result.Should().BeEmpty();
    }
}
