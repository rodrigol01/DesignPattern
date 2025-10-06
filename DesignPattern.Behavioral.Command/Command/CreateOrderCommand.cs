using DesignPatter.Behavioral.Command.Services;

namespace DesignPatter.Behavioral.Command.Command;

public sealed class CreateOrderCommand(IOrderService orderService, string product) : ICommand
{
    public int CommandId => 1;
    public void Execute() => orderService.CreateOrder(product);

    public void Undo() => orderService.CancelOrder(product);
}