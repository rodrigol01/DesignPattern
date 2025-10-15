using DesignPattern.Behavioral.Observer.AbstractObservableOrSubject;
using DesignPattern.Behavioral.Observer.AbstractObserver;
using DesignPattern.Behavioral.Observer.Message;

namespace DesignPattern.Behavioral.Observer.ConcreteObservableOrSubject;

public class InvoiceSubject : AbstractObservable<IAbstractObserver<Invoice>, Invoice>
{
    public void EmitInvoice(Invoice invoice)
    {
        Console.WriteLine($"Nota fiscal emitida: {invoice.Number}");
        Notify(invoice);
    }
}