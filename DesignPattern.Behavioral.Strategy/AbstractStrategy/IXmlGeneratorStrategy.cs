using System.Xml.Linq;
using DesignPattern.Behavioral.Strategy.Object;

namespace DesignPattern.Behavioral.Strategy.AbstractStrategy;

public interface IXmlGeneratorStrategy
{
    XDocument GenerateDocument(DocumentData documentData);
}