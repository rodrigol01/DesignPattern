using DesignPattern.AbstractFactory.Factories;
using DesignPattern.AbstractFactory.Objetos;

namespace DesignPattern.AbstractFactory.FamiliasDeObjetos;

public class PagamentoCartaoCreditoFactory : IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento() => new ProcessadorPagamentoCartaoCredito();

    public IEmissorRecibo CriarEmissorRecibo() => new EmissorReciboCartao();

    public INotificacao CriarNotificador() => new NotificadorSms();
}