namespace DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

public sealed class SmsNotificationChannel : INotificationChannel
{
    public void Notify(string title, string message) => Console.WriteLine("[SMS] " + title + " " + message);
}