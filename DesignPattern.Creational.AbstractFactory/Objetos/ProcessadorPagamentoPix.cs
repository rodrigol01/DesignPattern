using DesignPattern.AbstractFactory.Factories;

namespace DesignPattern.AbstractFactory.Objetos;

public class ProcessadorPagamentoPix : ProcessadorPagamentoAbstract
{
    protected override void Autorizar(decimal valor) => Console.WriteLine($"Autorizando PIX: R$ {valor}");

    protected override void Capturar(decimal valor) => Console.WriteLine($"Capturando PIX: R$ {valor}");
}