using DesignPattern.Behavioral.Iterator;
using DesignPattern.Behavioral.Iterator.Iterable;

var clientsOrder = new ClientsOrder("Rodrigo");

clientsOrder.AddOrder(new Order(1, "Notebook", 1000));
clientsOrder.AddOrder(new Order(2, "Mouse", 20));
clientsOrder.AddOrder(new Order(3, "Keyboard", 30));
Console.WriteLine(clientsOrder.ToString());

IEnumerator<Order> iterator = clientsOrder.GetEnumerator();

while (iterator.MoveNext()) 
    Console.WriteLine(iterator.Current);
    
iterator.Dispose();