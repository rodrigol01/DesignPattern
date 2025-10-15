using DesignPattern.Behavioral.Observer.AbstractObserver;
using DesignPattern.Behavioral.Observer.Message;

namespace DesignPattern.Behavioral.Observer.ConcreteObservers;

public class ReportObserver : IAbstractObserver<Invoice>
{
    public void Update(Invoice invoice)
        => Console.WriteLine($"Relatório de faturamento atualizado com NF {invoice.Number}");
}