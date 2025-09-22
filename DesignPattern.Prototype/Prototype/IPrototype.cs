namespace DesignPattern.Prototype.Prototype;

public interface IPrototype<out T>
{
    T Clone();
}