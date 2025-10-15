// See https://aka.ms/new-console-template for more information

using DesignPattern.Behavioral.Interpreter.AbstractExpression;
using DesignPattern.Behavioral.Interpreter.Context;
using DesignPattern.Behavioral.Interpreter.NonTerminalExpressions;
using DesignPattern.Behavioral.Interpreter.TerminalExpressions;

Console.WriteLine("Hello, World!");

var context = new DiscountContext { BaseValue = 1000m, IsVipClient = true, Quantity = 12 };

// Regra interpretada dinamicamente:
// Desconto total = Desconto VIP + Desconto por quantidade
IAbstractDiscountExpression expression =
    new AddExpression(new VipDiscountExpression(), new QuantityDiscountExpression());

var discount = expression.Interpret(context);
Console.WriteLine($"Desconto total aplicado: R$ {discount:F2}");
Console.WriteLine($"Valor final: R$ {context.BaseValue - discount:F2}");

//terminal expression

//terminal expression

//terminal expression

//non-terminal expression