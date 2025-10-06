namespace DesignPatter.Behavioral.Command.Services;

public interface IOrderService
{
    void CreateOrder(string product);
    void CancelOrder(string product);
    void UpdateOrder(string product, string newProduct);
}