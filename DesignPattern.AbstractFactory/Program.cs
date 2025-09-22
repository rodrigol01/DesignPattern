using DesignPattern.AbstractFactory.Factories;
using DesignPattern.AbstractFactory.FamiliasDeObjetos;

ExecutarPagamento(new PagamentoCartaoCreditoFactory(), 250.00m);
ExecutarPagamento(new PagamentoPixFactory(), 180.00m);
return;

void ExecutarPagamento(IPagamentoFactory factory, decimal valor)
{
    var processador = factory.CriarProcessadorPagamento();
    var recibo = factory.CriarEmissorRecibo();
    var notificador = factory.CriarNotificador();

    processador.Processar(valor);
    recibo.Gerar(valor);
    notificador.Notificar("Pagamento realizado com sucesso.");
}
