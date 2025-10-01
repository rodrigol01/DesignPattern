using DesginPattern.FlyWeigth.Objeto;

namespace DesginPattern.FlyWeigth.Provider;

public class ProdutoProvider
{
    //também conhecido como flyweitght ou server-side-cache e não pode nunca ser transient quando usado com DI
    private readonly Dictionary<string, Produto> _cache = new();

    public Produto ObterProduto(string codigo, string descricao, string unidadeDeMedida, decimal aliquotaIcms)
    {
        if (!_cache.ContainsKey(codigo))
        {
            Console.WriteLine($"[Provider/FlyWeight] Carregando produto {codigo} na memória...");
            _cache[codigo] = new Produto(codigo, descricao, unidadeDeMedida, aliquotaIcms);
        }
        return _cache[codigo];
    }
}