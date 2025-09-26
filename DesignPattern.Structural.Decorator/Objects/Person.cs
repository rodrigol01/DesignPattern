namespace DesignPattern.Structural.Decorator.Objects;

public class Person(string firstName, string lastName)
{
    private string FirstName { get; } = firstName;
    private string LastName { get; } = lastName;

    public override string ToString() => FirstName + " " + LastName;
}