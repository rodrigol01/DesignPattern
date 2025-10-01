using DesignPattern.Structural.Proxy.Objeto;

namespace DesignPattern.Structural.Proxy.Proxy;

public class RelatorioProxy(string usuario) : IRelatorio
{
    private RelatorioFinanceiro? _relatorio;
    

    public void Gerar()
    {
        if (!TemPermissao())
        {
            Console.WriteLine($"[ACESSO NEGADO] Usuário '{usuario}' não tem permissão para gerar relatório financeiro.");
            return;
        }

        // Lazy loading: só cria se realmente precisar
        _relatorio ??= new RelatorioFinanceiro();
        _relatorio.Gerar();
    }
    
    private bool TemPermissao() => usuario.Equals("admin", StringComparison.OrdinalIgnoreCase);
}