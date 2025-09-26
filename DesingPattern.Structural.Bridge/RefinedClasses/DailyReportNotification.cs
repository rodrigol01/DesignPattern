public sealed class DailyReportNotification(INotificationChannel channel) : AbstractNotificationBridge(channel)
{
    private readonly INotificationChannel _channel = channel;
    public override void Notify(string message) => _channel.Notify("Daily Report", message);
}