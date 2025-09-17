namespace DesignPattern.FactoryMethod;

public sealed class WordDocumento : IDocumento
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimindo Word");
    }
}