using DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

namespace DesingPattern.Structural.Bridge.Bridge;

public abstract class AbstractNotificationBridge(INotificationChannel channel)
{
    public abstract void Notify(string message);
}