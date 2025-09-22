namespace DesignPattern.FactoryMethod.Objetos;

public sealed class PdfDocumento : IDocumento
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimindo PDF");
    }
}