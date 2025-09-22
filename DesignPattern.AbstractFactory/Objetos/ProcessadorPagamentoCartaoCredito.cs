using DesignPattern.AbstractFactory.Factories;

namespace DesignPattern.AbstractFactory.Objetos;

public class ProcessadorPagamentoCartaoCredito : ProcessadorPagamentoAbstract
{
    protected override void Autorizar(decimal valor) => Console.WriteLine($"Autorizando CC: R$ {valor}");

    protected override void Capturar(decimal valor) => Console.WriteLine($"Capturando CC: R$ {valor}");
}