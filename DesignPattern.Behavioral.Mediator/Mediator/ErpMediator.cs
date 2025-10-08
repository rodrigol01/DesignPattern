using DesignPattern.Behavioral.Mediator.Colleagues;

namespace DesignPattern.Behavioral.Mediator.Mediator;

public sealed class ErpMediator : IMediator
{
    private readonly List<IMediatorColleague> _modules = [];

    public void RegisterModule(IMediatorColleague module)
    {
        if (!_modules.Contains(module))
        {
            _modules.Add(module);
            module.SetMediator(this);
        }
    }
    
    public void Notify(object sender, string sourceEvent, object? data = null)
    {
        if (sender.GetType() == typeof(FinancialModule)
            && sourceEvent == "pagamento_efetuado"
            && data is string orderId)
        {
            var inventory = _modules.OfType<InventoryModule>().FirstOrDefault();
            inventory?.ReleaseItem(orderId);
        }
    }
}