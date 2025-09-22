namespace DesignPattern.AbstractFactory.Objetos;

public class EmissorReciboPix : IEmissorRecibo
{
    public void Gerar(decimal valor) => Console.WriteLine($"Emitindo recibo PIX... R$ {valor}");
}