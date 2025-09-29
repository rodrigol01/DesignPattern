using DesignPattern.Composite.ComposableObjects;

var parent = new XmlParentElement("Parent");
var child1 = new XmlChildElement("Rodrigo_Leonardo", "No children");
var subParent = new XmlParentElement("Dionatan_Silva");
var child2 = new XmlChildElement("Yasmin_Silva", "Just a little girl");
var child3 = new XmlChildElement("Guilherme_Lemes", "18 yo brother");

parent.AddChild(child1);
parent.AddChild(subParent);
parent.AddChild(child3);
subParent.AddChild(child2);

var xml = parent.Generate();
parent.Imprimir();

Console.WriteLine("--------------------------");
Console.WriteLine(xml.ToString());