using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Services.BulletinDeliveryService;

namespace ServicesTests.MessageDeliveryServiceTests;

public class ReadResponseTests
{
    [Test]
    public void SuccessResponse_ParsedCorrectly()
    {
        // Arrange
        const string xml = """
                           <?xml version="1.0" encoding="UTF-8"?>
                           <bulletin>
                               <to-param>1234567</to-param>
                               <bulletin-uri>/api/account/ACCOUNT_CODE/bulletins/1234567.xml</bulletin-uri>
                           </bulletin>
                           """;

        // Act
        var result = BulletinDeliveryService.ReadResponse(xml);

        // Assert
        using var scope = new AssertionScope();
        result.IsSuccessful.Should().BeTrue();
        result.BulletinId.Should().Be(1_234_567);
        result.ErrorCode.Should().BeNull();
        result.ErrorMessages.Should().BeEmpty();
    }

    [Test]
    public void ErrorResponse_ParsedCorrectly()
    {
        // Arrange
        const string xml = """
                           <?xml version="1.0" encoding="UTF-8"?>
                           <errors>
                               <code>AB-10000</code>
                               <error>Error one</error>
                               <error>Error two</error>
                           </errors>
                           """;

        // Act
        var result = BulletinDeliveryService.ReadResponse(xml);

        // Assert
        using var scope = new AssertionScope();
        result.IsSuccessful.Should().BeFalse();
        result.BulletinId.Should().BeNull();
        result.ErrorCode.Should().Be("AB-10000");
        result.ErrorMessages.Should().HaveCount(2);
    }

    [Test]
    public void InvalidResponse_ParsedCorrectly()
    {
        // Arrange
        const string xml = """
                           <?xml version="1.0" encoding="UTF-8"?>
                           <abc>
                               <code>AB-10000</code>
                               <error>Error one</error>
                               <error>Error two</error>
                           </abc>
                           """;

        // Act
        var result = BulletinDeliveryService.ReadResponse(xml);

        // Assert
        using var scope = new AssertionScope();
        result.IsSuccessful.Should().BeFalse();
        result.BulletinId.Should().BeNull();
        result.ErrorCode.Should().BeEmpty();
        result.ErrorMessages.Should().HaveCount(1);
        result.ErrorMessages[0].Should().Be("Unexpected response format returned by GovDelivery");
    }
}
