using DesignPattern.Behavioral.Interpreter.AbstractExpression;
using DesignPattern.Behavioral.Interpreter.Context;

namespace DesignPattern.Behavioral.Interpreter.TerminalExpressions;

public class QuantityDiscountExpression : IAbstractDiscountExpression
{
    public decimal Interpret(DiscountContext context) => context.Quantity >= 10 ? context.BaseValue * 0.05m : 0m;
}