using DesignPatter.Behavioral.Command.Services;

namespace DesignPatter.Behavioral.Command.Command;

public sealed class UpdateOrderCommand(IOrderService orderService, string product, string newProduct) : ICommand
{
    public int CommandId => 2;
    public void Execute() => orderService.UpdateOrder(product, newProduct);

    public void Undo() => orderService.UpdateOrder(product, newProduct);
}