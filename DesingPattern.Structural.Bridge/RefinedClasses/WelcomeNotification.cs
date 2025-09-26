using DesingPattern.Structural.Bridge.Bridge;
using DesingPattern.Structural.Bridge.ImplementorAndConcreteImplementor;

namespace DesingPattern.Structural.Bridge.RefinedClasses;

public sealed class WelcomeNotification(INotificationChannel channel) : AbstractNotificationBridge(channel)
{
    private readonly INotificationChannel _channel = channel;
    public override void Notify(string message) => _channel.Notify("Welcome visitor!", message);
}