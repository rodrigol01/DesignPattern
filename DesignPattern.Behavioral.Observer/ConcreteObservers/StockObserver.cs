using DesignPattern.Behavioral.Observer.AbstractObserver;
using DesignPattern.Behavioral.Observer.Message;

namespace DesignPattern.Behavioral.Observer.ConcreteObservers;

public class StockObserver : IAbstractObserver<Invoice>
{
    public void Update(Invoice invoice) => Console.WriteLine($"Estoque atualizado após emissão da NF {invoice.Number}");
}