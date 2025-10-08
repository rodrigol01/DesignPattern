namespace DesignPattern.Behavioral.Iterator.Iterable;

public class Order(int id, string product, decimal price)
{
    public int Id { get; set; } = id;
    public string Product { get; set; } = product;
    public decimal Price { get; set; } = price;

    public override string ToString() => $"Pedido {Id}: {Product} - {Price}";
}