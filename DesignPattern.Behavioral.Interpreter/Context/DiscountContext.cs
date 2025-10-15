namespace DesignPattern.Behavioral.Interpreter.Context;

public class DiscountContext
{
    public decimal BaseValue { get; set; }
    public bool IsVipClient { get; set; }
    public int Quantity { get; set; }
}