using DesignPattern.Prototype.Prototype;

namespace DesignPattern.Prototype.Objetos;

public class ProductOwnerEmployee : Employee
{
    public int WorkingProjects { get; set; }
    
    public override Employee Clone() => (Employee)MemberwiseClone();
    
    public override string ToString() => base.ToString() + $" - WorkingProjects: {WorkingProjects}";
}