using DesignPattern.Behavioral.Mediator.Mediator;

namespace DesignPattern.Behavioral.Mediator.Colleagues;

public class InventoryModule(IMediator mediator) : ModuleBase(mediator), IMediatorColleague
{
    private readonly HashSet<string> _reservedItems = [];

    public void ReserveItem(string orderId)
    {
        _reservedItems.Add(orderId);
        Console.WriteLine($"Item reservado para pedido: {orderId}");
    }
    
    public void ReleaseItem(string orderId)
    {
        if (_reservedItems.Remove(orderId))
            Console.WriteLine($"Estoque liberado para pedido {orderId}");
    }
}