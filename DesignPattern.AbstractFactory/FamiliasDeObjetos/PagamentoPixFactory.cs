public class PagamentoPixFactory : IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento() => new ProcessadorPagamentoPix();

    public IEmissorRecibo CriarEmissorRecibo() => new EmissorReciboPix();

    public INotificacao CriarNotificador() => new NotificadorEmail();
}