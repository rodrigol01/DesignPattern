public interface IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento();
    public IEmissorRecibo CriarEmissorRecibo();
    public INotificacao CriarNotificador();
}