// See https://aka.ms/new-console-template for more information

using DesignPattern.Behavioral.Observer.ConcreteObservableOrSubject;
using DesignPattern.Behavioral.Observer.ConcreteObservers;
using DesignPattern.Behavioral.Observer.Message;

var invoiceSubject = new InvoiceSubject();

invoiceSubject.Attach(new StockObserver());
invoiceSubject.Attach(new FinanceObserver());
invoiceSubject.Attach(new ReportObserver());

var invoice = new Invoice
{
    Number = "1",
    Total = 100
};

var invoice2 = new Invoice
{
    Number = "2",
    Total = 100
};

invoiceSubject.EmitInvoice(invoice);
invoiceSubject.EmitInvoice(invoice2);