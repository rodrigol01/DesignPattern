using DesignPattern.Behavioral.Interpreter.AbstractExpression;
using DesignPattern.Behavioral.Interpreter.Context;

namespace DesignPattern.Behavioral.Interpreter.TerminalExpressions;

public class BaseValueExpression : IAbstractDiscountExpression
{
    public decimal Interpret(DiscountContext context) => context.BaseValue;
}