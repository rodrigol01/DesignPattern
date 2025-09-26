// See https://aka.ms/new-console-template for more information

using DesignPattern.Prototype.Objetos;

Console.WriteLine("Hello, World!");

var rodrigoSoftwareDeveloper = new SoftwareDeveloperEmployee()
{
    Name = "Rodrigo Software Developer",
    Position = "Full Stack Developer",
    Salary = 6000,
    Stack = "C# .NET Angular Sql"
};

var rodrigoProductOwner = new ProductOwnerEmployee()
{
    Name = "Rodrigo Product Owner",
    Position = "Product Owner",
    Salary = 123000,
    WorkingProjects = 5
};

//cloning using prototype property... maria has the same config from rodrigo, only small difference is the name
var mariaSoftwareDeveloper = rodrigoSoftwareDeveloper.Clone();
mariaSoftwareDeveloper.Name = "Maria Software Developer";

var mariaProductOwner = rodrigoProductOwner.Clone();
mariaProductOwner.Name = "Maria Product Owner";

Console.WriteLine(rodrigoSoftwareDeveloper);
Console.WriteLine("----------------------");
Console.WriteLine(mariaSoftwareDeveloper);
Console.WriteLine("----------------------");
Console.WriteLine(rodrigoProductOwner);
Console.WriteLine("----------------------");
Console.WriteLine(mariaProductOwner);