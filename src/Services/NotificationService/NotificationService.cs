using Services.BulletinDeliveryService;
using Services.MailRetrievalService;
using Services.Repositories.Alerts;

namespace Services.NotificationService;

public interface INotificationService
{
    // Email service administrators with delivery failure info.
    // (Get recipients from app settings.)
    // Use the parameters to build an email with subject line.
    Task SendAsync(AlertMessage alertMessage, AlertRecord alert, BulletinDeliveryResult deliveryResult,
        CancellationToken token = default);

    // Email tech support with exception details.
    // (Get recipient from app settings.)
    Task SendAsync(Exception ex);
}

public class NotificationService : INotificationService
{
    public Task SendAsync(AlertMessage alertMessage, AlertRecord alert, BulletinDeliveryResult deliveryResult,
        CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task SendAsync(Exception ex)
    {
        return Task.CompletedTask;
    }
}
