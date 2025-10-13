// See https://aka.ms/new-console-template for more information

using DesignPattern.Behavioral.Strategy.ConcreteStrategy;
using DesignPattern.Behavioral.Strategy.Context;
using DesignPattern.Behavioral.Strategy.Object;

Console.WriteLine("Hello, World!");

var data = new DocumentData("35", "123456", "12345678000199", "Empresa XPTO LTDA");
var context = new XmlGeneratorContext(new NfeGeneratorXml());
var nfeXml = context.Generate(data);
Console.WriteLine("NF-e XML:");
Console.WriteLine(nfeXml);

// Troca de estratégia em tempo de execução
context.SetStrategy(new CteXmlGenerator());
var cteXml = context.Generate(data);
Console.WriteLine("\n CT-e XML:");
Console.WriteLine(cteXml);