using Services.BulletinDeliveryService;

namespace Services.MailParserService;

public interface IMailParserService
{
    List<string> ParseMail(string mail);
    Bulletin? ParseAlert(string alert);
}

public class MailParserService : IMailParserService
{
    public List<string> ParseMail(string mail)
    {
        return
        [
            "Applying Actions on reading: Gwinnett Tech:PMHR:001h at 11/29/2026 01:00:00 with value 36.6425148",
            "Applying Actions on reading: Macon-Allied:PMHR:001h at 11/29/2026 01:00:00 with value 41.1430204",
        ];
    }

    public Bulletin? ParseAlert(string alert)
    {
        return
            new Bulletin
            {
                Pollutant = Pollutant.O3,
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
            };
    }
}
