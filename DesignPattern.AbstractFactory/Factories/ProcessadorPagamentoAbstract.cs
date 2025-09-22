// See https://aka.ms/new-console-template for more information

namespace DesignPattern.AbstractFactory.Factories;

public abstract class ProcessadorPagamentoAbstract
{
    //utilizando o recurso do template method junto do abstract factory
    public void Processar(decimal valor)
    {
        Validar(valor);
        Autorizar(valor);
        Capturar(valor);
        Console.WriteLine("Processamento finalizado...");
    }

    protected virtual void Validar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Pagamento com valor zero ou menor não é permitido.");
    }

    protected abstract void Autorizar(decimal valor);
    protected abstract void Capturar(decimal valor);
}