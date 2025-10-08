namespace DesignPattern.Behavioral.Mediator.Mediator;

public interface IMediator
{
    void Notify(object sender, string sourceEvent, object? data = null);
}