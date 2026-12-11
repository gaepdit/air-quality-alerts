using Services.MessageDeliveryService;

namespace Services.MailParserService;

public interface IMailParserService
{
    OutgoingMessage ParseMail(string mail);
}

public class MailParserService : IMailParserService
{
    public OutgoingMessage ParseMail(string mail)
    {
        return new OutgoingMessage
        {
            TemplateHeader = "Sample template header",
            Subject = "Air Quality Monitor Alert",
            Body = """
                   Location: Cumming
                   County: Forsyth
                   Monitor ID: GA-001
                   Pollutant: Ozone
                   AQI: 125
                   Concentration: 0.085
                   Unit: ppm
                   Alert Level: Orange
                   Monitoring Date: December 9, 2026, 2:00 PM -05:00
                   """,
            Topics = ["Topic1", "Topic2"],
            AsDraft = true,
        };
    }
}
