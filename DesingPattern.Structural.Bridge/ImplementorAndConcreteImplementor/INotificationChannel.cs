namespace DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

public interface INotificationChannel
{
    void Notify(string title, string message);
}