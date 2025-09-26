namespace DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

public sealed class WhatsAppNotificationChannel : INotificationChannel
{
    public void Notify(string title, string message) => Console.WriteLine("[WPP] " + title + " " + message);
}