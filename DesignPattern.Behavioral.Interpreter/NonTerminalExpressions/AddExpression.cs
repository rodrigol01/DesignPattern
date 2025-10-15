using DesignPattern.Behavioral.Interpreter.AbstractExpression;
using DesignPattern.Behavioral.Interpreter.Context;

namespace DesignPattern.Behavioral.Interpreter.NonTerminalExpressions;

public class AddExpression(IAbstractDiscountExpression left, IAbstractDiscountExpression right)
    : IAbstractDiscountExpression
{
    public decimal Interpret(DiscountContext context) => left.Interpret(context) + right.Interpret(context);
}