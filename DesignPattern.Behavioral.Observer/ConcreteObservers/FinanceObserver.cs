using DesignPattern.Behavioral.Observer.AbstractObserver;
using DesignPattern.Behavioral.Observer.Message;

namespace DesignPattern.Behavioral.Observer.ConcreteObservers;

public class FinanceObserver : IAbstractObserver<Invoice>
{
    public void Update(Invoice invoice) => Console.WriteLine($"Contas a receber lançadas para NF {invoice.Number}");
}