using System.Xml.Linq;
using DesignPattern.Behavioral.Strategy.AbstractStrategy;
using DesignPattern.Behavioral.Strategy.Object;

namespace DesignPattern.Behavioral.Strategy.Context;

public class XmlGeneratorContext(IXmlGeneratorStrategy strategy)
{
    private IXmlGeneratorStrategy _strategy = strategy;

    public void SetStrategy(IXmlGeneratorStrategy strategy) => _strategy = strategy;
    public XDocument Generate(DocumentData data) => _strategy.GenerateDocument(data);
}