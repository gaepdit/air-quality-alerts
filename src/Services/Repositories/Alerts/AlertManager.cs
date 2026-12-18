using Services.MailParserService;
using Services.MailRetrievalService;

namespace Services.Repositories.Alerts;

public interface IAlertManager
{
    Task<AlertMessageRecord> CreateAsync(AlertMessage message, CancellationToken token = default);

    Task SaveChangesAsync(AlertMessageRecord record, CancellationToken token = default);
}

public class AlertManager(IAlertRepository repository, IMailParserService parser) : IAlertManager
{
    public async Task<AlertMessageRecord> CreateAsync(AlertMessage message, CancellationToken token = default)
    {
        var record = new AlertMessageRecord(message);

        if (message.Body == null)
        {
            record.Invalidate("Email body is empty");
            await repository.InsertAsync(record, token).ConfigureAwait(false);
            return record;
        }

        var alerts = parser.ParseMail(message.Body);

        if (alerts.All(string.IsNullOrWhiteSpace))
        {
            record.Invalidate("Email contains no valid alerts");
            await repository.InsertAsync(record, token).ConfigureAwait(false);
            return record;
        }

        record.Validate();

        foreach (var alert in alerts)
            record.Alerts.Add(new AlertRecord(alert, parser.ParseAlert(alert), message.AsDraft));

        await repository.InsertAsync(record, token).ConfigureAwait(false);
        return record;
    }

    public async Task SaveChangesAsync(AlertMessageRecord record, CancellationToken token = default)
    {
        await repository.UpdateAsync(record, token).ConfigureAwait(false);
    }
}
