using System.Xml.Linq;
using DesignPattern.Behavioral.Strategy.AbstractStrategy;
using DesignPattern.Behavioral.Strategy.Object;

namespace DesignPattern.Behavioral.Strategy.ConcreteStrategy;

public sealed class NfeGeneratorXml : IXmlGeneratorStrategy
{
    public XDocument GenerateDocument(DocumentData documentData)
    {
        return new XDocument(new XElement("NFe",
            new XElement("infNFe",
                new XElement("ide",
                    new XElement("cUF", documentData.StateCode),
                    new XElement("nNF", documentData.DocumentNumber)),
                new XElement("emit",
                    new XElement("CNPJ", documentData.EmitterCnpj),
                    new XElement("xNome", documentData.EmitterName)))));
    }
}