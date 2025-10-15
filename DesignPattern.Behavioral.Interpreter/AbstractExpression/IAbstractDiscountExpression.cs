using DesignPattern.Behavioral.Interpreter.Context;

namespace DesignPattern.Behavioral.Interpreter.AbstractExpression;

public interface IAbstractDiscountExpression
{
    decimal Interpret(DiscountContext context);
}