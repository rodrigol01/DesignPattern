using System.Xml.Linq;
using DesignPattern.Composite.CommonInterfaceComposite;

namespace DesignPattern.Composite.ComposableObjects;

public class XmlParentElement(string key) : IXmlParentElement
{
    private readonly List<IXmlElement> _children = [];

    public string Key { get; } = key;

    public XElement Generate()
    {
        var parent = new XElement(Key);

        foreach (var child in _children)
            parent.Add(child.Generate());

        return parent;
    }

    public void Imprimir(int level = 0)
    {
        var indentation = new string(' ', level * 2);
        Console.WriteLine($"{indentation}+ {Key}");
        foreach (var child in _children) child.Imprimir(level + 1);
    }

    public void AddChild(IXmlElement child) => _children.Add(child);

    public void AddChildren(IList<IXmlElement> children) => _children.AddRange(children);
}