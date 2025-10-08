using System.Collections;
using DesignPattern.Behavioral.Iterator.Iterator;

namespace DesignPattern.Behavioral.Iterator.Iterable;

public class ClientsOrder(string clientName) : IEnumerable<Order>
{
    private readonly List<Order> _orders = [];
    public string ClientName { get; set; } = clientName;

    public void AddOrder(Order order) => _orders.Add(order);

    public IEnumerator<Order> GetEnumerator() => new OrderIterator(_orders);

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString()
    {
        var orderListMessage = string.Empty;
        orderListMessage += ClientName + "\n";

        foreach (var order in _orders)
        {
            orderListMessage += "------------------------\n";
            orderListMessage += order.Id + " - " + order.Product + " - " + order.Price + "\n";
        }
        return orderListMessage;
    }
}