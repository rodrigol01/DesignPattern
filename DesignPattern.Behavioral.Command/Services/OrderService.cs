namespace DesignPatter.Behavioral.Command.Services;

public sealed class OrderService : IOrderService
{
    
    public void CreateOrder(string product) => Console.WriteLine("Ordering product: " + product);

    public void CancelOrder(string product) => Console.WriteLine("Canceling product: " + product);
    
    public void UpdateOrder(string product, string newProduct) 
        => Console.WriteLine("Update product: " + product + " to: " + newProduct);
}