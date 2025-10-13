using System.Xml.Linq;
using DesignPattern.Behavioral.Strategy.AbstractStrategy;
using DesignPattern.Behavioral.Strategy.Object;

namespace DesignPattern.Behavioral.Strategy.ConcreteStrategy;

public sealed class CteXmlGenerator : IXmlGeneratorStrategy
{
    public XDocument GenerateDocument(DocumentData documentData)
    {
        return new XDocument(new XElement("CTe",
            new XElement("infCte",
                new XElement("ide",
                    new XElement("cUF", documentData.StateCode),
                    new XElement("nCT", documentData.DocumentNumber)),
                new XElement("emit",
                    new XElement("CNPJ", documentData.EmitterCnpj),
                    new XElement("xNome", documentData.EmitterName)))));
    }
}