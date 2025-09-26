using DesignPattern.AbstractFactory.Factories;
using DesignPattern.AbstractFactory.Objetos;

namespace DesignPattern.AbstractFactory.FamiliasDeObjetos;

public class PagamentoPixFactory : IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento() => new ProcessadorPagamentoPix();

    public IEmissorRecibo CriarEmissorRecibo() => new EmissorReciboPix();

    public INotificacao CriarNotificador() => new NotificadorEmail();
}