using DesignPattern.Composite.CommonInterfaceComposite;

namespace DesignPattern.Composite.ComposableObjects;

public interface IXmlParentElement : IXmlElement
{
    void AddChild(IXmlElement child);
    void AddChildren(IList<IXmlElement> children);
}