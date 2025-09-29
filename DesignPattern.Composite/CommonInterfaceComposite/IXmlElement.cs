using System.Xml.Linq;

namespace DesignPattern.Composite.CommonInterfaceComposite;

public interface IXmlElement
{
    string Key { get; }
    XElement Generate();

    void Imprimir(int level = 0);
}