using System.Collections;
using DesignPattern.Behavioral.Iterator.Iterable;

namespace DesignPattern.Behavioral.Iterator.Iterator;

public class OrderIterator(List<Order> orders) : IEnumerator<Order>
{
    private int _position = -1;

    public bool MoveNext()
    {
        ++_position;
        return _position < orders.Count;
    }

    public void Reset() => _position = -1;

    public Order Current => orders[_position];

    Order IEnumerator<Order>.Current => Current;

    object? IEnumerator.Current => Current;

    public void Dispose()
    {
    }
}