using DesignPattern.Behavioral.Mediator.Mediator;

namespace DesignPattern.Behavioral.Mediator.Colleagues;

public class FinancialModule(IMediator mediator) : ModuleBase(mediator), IMediatorColleague
{
    public void RegisterPayment(string orderId)
    {
        Console.WriteLine($"Pagamento registrado para pedido {orderId}");
        Mediator?.Notify(this, "pagamento_efetuado", orderId);
    }
}