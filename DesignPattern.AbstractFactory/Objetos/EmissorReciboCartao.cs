public class EmissorReciboCartao : IEmissorRecibo
{
    public void Gerar(decimal valor) => Console.WriteLine($"Emitindo recibo CC... R$ {valor}");
}