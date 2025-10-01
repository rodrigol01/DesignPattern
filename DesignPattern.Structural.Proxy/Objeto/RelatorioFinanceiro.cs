namespace DesignPattern.Structural.Proxy.Objeto;

public class RelatorioFinanceiro : IRelatorio
{
    public void Gerar() => Console.WriteLine("[Relatório financeiro] Hello, World!");
}