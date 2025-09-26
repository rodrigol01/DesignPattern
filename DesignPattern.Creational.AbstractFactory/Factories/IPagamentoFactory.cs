using DesignPattern.AbstractFactory.Objetos;

namespace DesignPattern.AbstractFactory.Factories;

public interface IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento();
    public IEmissorRecibo CriarEmissorRecibo();
    public INotificacao CriarNotificador();
}