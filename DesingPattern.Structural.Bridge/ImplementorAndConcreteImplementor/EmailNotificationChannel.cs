namespace DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

public sealed class EmailNotificationChannel : INotificationChannel
{
    public void Notify(string title, string message) => Console.WriteLine("[EMAIL] " + title + " " + message);
}