namespace DesignPattern.Behavioral.Observer.AbstractObserver;

public interface IAbstractObserver<in TMessage> where TMessage : class
{
    void Update(TMessage invoice);
}