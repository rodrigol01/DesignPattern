using DesignPattern.Prototype.Prototype;

namespace DesignPattern.Prototype.Objetos;

public class SoftwareDeveloperEmployee : Employee
{
    public string Stack { get; set; }
    
    public override Employee Clone() => (Employee)MemberwiseClone();

    public override string ToString() => base.ToString() + $" - Stack: {Stack}";
}