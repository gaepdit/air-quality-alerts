using Microsoft.Graph.Models;
using Services.BulletinDeliveryService;
using Services.MailRetrievalService;
using Services.Repositories.Pagination;
using System.Linq.Expressions;

namespace Services.Repositories.Alerts;

// Alert Messages and Alerts tables
public interface IAlertRepository
{
    Task InsertAsync(AlertMessageRecord entity, CancellationToken token = default);

    Task UpdateAsync(AlertMessageRecord entity, CancellationToken token = default);

    Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging, CancellationToken token = default)
    {
        return Task.FromResult(
        new PaginatedResult<AlertMessageRecord>([], 0, paging));
    }

    Task<int> CountAllAsync(CancellationToken token = default);
}

public class AlertRepository : IAlertRepository
{
    // TODO: Remove temporary mock data once database integration is complete.
    private readonly List<AlertMessageRecord> _records = CreateSampleRecords();
    public Task InsertAsync(AlertMessageRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAsync(AlertMessageRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default)
    {
        return Task.FromResult<AlertMessageRecord?>(null);
    }

    public Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        // TODO: Replace mock data retrieval with database retrieval,
        // including reverse chronological sorting and pagination.
        //return Task.FromResult(new PaginatedResult<AlertMessageRecord>([], 0, paging));

        var records = _records
                      .OrderByDescending(x => x.AlertMessage.SentDateTime)
                      .ThenByDescending(x => x.Id)
                      .Skip(paging.Skip)
                      .Take(paging.Take)
                      .ToList();

        return Task.FromResult(new PaginatedResult<AlertMessageRecord>(records, _records.Count, paging));
    }

    public Task<int> CountAllAsync(CancellationToken token = default)
    {
        return Task.FromResult(0);
    }

    // TODO: Remove this temporary method once database integration is complete.
    // Generates sample email records for Message Log UI testing.
    private static List<AlertMessageRecord> CreateSampleRecords()
    {
        var records = new List<AlertMessageRecord>();

        string[] locations =
        [
            "Cumming",
            "Gwinnett Tech",
            "Macon-Allied",
            "Warner Robins",
            "Atlanta",
            "Augusta",
            "Savannah",
            "Athens"
        ];

        for (int i = 1; i <= 50; i++)
        {
            var location = locations[(i - 1) % locations.Length];

            var sentDate = DateTimeOffset.Now.AddMinutes(-30 * i);

            var asDraft = i % 3 == 0;

            var subject = asDraft
                ? $"TEST Air Quality Alert - {location}"
                : $"Air Quality Alert - {location}";

            var alertContent =
                $"Applying Actions on reading: {location}:PMHR:001h " +
                $"at {sentDate:MM/dd/yyyy HH:mm:ss} " +
                $"with value {35.50 + i:F2}";

            var message = new Message
            {
                Id = Guid.NewGuid().ToString(),

                InternetMessageId =
                    $"<sample-alert-{i}@example.com>",

                Subject = subject,

                SentDateTime = sentDate,

                From = new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = "monitor@example.com"
                    }
                },

                Body = new ItemBody
                {
                    ContentType = BodyType.Text,
                    Content = alertContent
                }
            };

            var alertMessage = new AlertMessage(message);

            var record = new AlertMessageRecord(alertMessage);

            // Scenario 1: Invalid email.
            if (i % 5 == 0)
            {
                record.Invalidate(
                    "Unable to identify a valid alert in the email.");

                records.Add(record);
                continue;
            }

            // Scenario 2: Email not yet processed.
            if (i % 7 == 0)
            {
                records.Add(record);
                continue;
            }

            // Scenario 3: Valid email.
            record.Validate();

            var bulletin = new Bulletin
            {
                Pollutant = Pollutant.O3,

                Subject = $"Air Quality Monitor Alert - {location}",

                Body = $"""
                        Location: {location}
                        Monitor ID: GA-{i:D3}
                        Pollutant: Ozone
                        AQI: {100 + i}
                        Concentration: 0.085
                        Unit: ppm
                        Alert Level: Orange
                        Monitoring Date: {sentDate:MMMM d, yyyy, h:mm tt zzz}
                        """,

                Topics = ["Topic1", "Topic2"]
            };

            var alert = new AlertRecord(
                alertContent,
                bulletin,
                asDraft);

            record.Alerts.Add(alert);

            // Scenario 4: Multiple alerts in one email.
            if (i % 4 == 0)
            {
                var secondLocation =
                    locations[i % locations.Length];

                var secondAlertContent =
                    $"Applying Actions on reading: " +
                    $"{secondLocation}:PMHR:001h " +
                    $"at {sentDate:MM/dd/yyyy HH:mm:ss} " +
                    $"with value 45.80";

                var secondBulletin = new Bulletin
                {
                    Pollutant = Pollutant.O3,

                    Subject =
                        $"Air Quality Monitor Alert - {secondLocation}",

                    Body = $"""
                            Location: {secondLocation}
                            Monitor ID: GA-{i + 100:D3}
                            Pollutant: Ozone
                            AQI: 135
                            Concentration: 0.095
                            Unit: ppm
                            Alert Level: Orange
                            Monitoring Date: {sentDate:MMMM d, yyyy, h:mm tt zzz}
                            """,

                    Topics = ["Topic1", "Topic2"]
                };

                record.Alerts.Add(
                    new AlertRecord(
                        secondAlertContent,
                        secondBulletin,
                        asDraft));
            }

            // Scenario 5: Invalid individual alert.
            if (i % 6 == 0)
            {
                record.Alerts.Add(
                    new AlertRecord(
                        "Invalid alert content - missing monitor information.",
                        null,
                        asDraft));
            }

            records.Add(record);
        }

        return records;
    }
}
