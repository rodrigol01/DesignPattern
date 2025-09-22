namespace DesignPattern.Prototype.Prototype;

public abstract class Employee : IPrototype<Employee>
{
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public abstract Employee Clone();

    public override string ToString()
        => $"{Name} - {Position} - R${Salary}";
}