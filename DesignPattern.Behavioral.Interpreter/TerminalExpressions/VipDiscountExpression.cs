using DesignPattern.Behavioral.Interpreter.AbstractExpression;
using DesignPattern.Behavioral.Interpreter.Context;

namespace DesignPattern.Behavioral.Interpreter.TerminalExpressions;

public class VipDiscountExpression : IAbstractDiscountExpression
{
    public decimal Interpret(DiscountContext context) => context.IsVipClient ? context.BaseValue * 0.1m : 0m;
}