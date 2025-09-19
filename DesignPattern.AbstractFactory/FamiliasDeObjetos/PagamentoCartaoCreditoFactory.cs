public class PagamentoCartaoCreditoFactory : IPagamentoFactory
{
    public ProcessadorPagamentoAbstract CriarProcessadorPagamento() => new ProcessadorPagamentoCartaoCredito();

    public IEmissorRecibo CriarEmissorRecibo() => new EmissorReciboCartao();

    public INotificacao CriarNotificador() => new NotificadorSms();
}