using System.Xml.Linq;
using DesignPattern.Composite.CommonInterfaceComposite;

namespace DesignPattern.Composite.ComposableObjects;

public class XmlChildElement(string key, string value) : IXmlElement
{
    public string Key { get; } = key;
    public string? Value { get; } = value;


    public XElement Generate() => new(Key, Value);

    public void Imprimir(int level = 0)
    {
        var indentacao = new string(' ', level * 2);
        Console.WriteLine($"{indentacao}- {Key}: {Value}");
    }
}