using DesignPattern.Behavioral.Observer.AbstractObserver;

namespace DesignPattern.Behavioral.Observer.AbstractObservableOrSubject;

public abstract class AbstractObservable<TObserver, TMessage>
    where TObserver : class, IAbstractObserver<TMessage>
    where TMessage : class
{
    private readonly List<TObserver> _observers = [];

    public void Attach(TObserver observer) => _observers.Add(observer);
    public void Detach(TObserver observer) => _observers.Remove(observer);

    protected void Notify(TMessage invoice)
    {
        foreach (var observer in _observers)
            observer.Update(invoice);
    }
}