//também conhecido como Providar ou Cache (geralmente server-side-cache)

using DesginPattern.FlyWeigth;
using DesginPattern.FlyWeigth.Objeto;
using DesginPattern.FlyWeigth.Provider;

Console.WriteLine("Hello, World!");

var produtoProvider = new ProdutoProvider();

var notaFiscalItems = new List<NotaFiscalItem>
{
    new(produtoProvider.ObterProduto("001", "caneta azul", "UN", 17.5m), 10, 2.5m),
    new(produtoProvider.ObterProduto("002", "caneta preta", "UN", 17.5m), 10, 2.5m),
    new(produtoProvider.ObterProduto("001", "caneta azul", "UN", 17.5m), 5, 2.4m),
    new(produtoProvider.ObterProduto("001", "caneta azul", "UN", 17.5m), 3, 2.2m),
};

foreach (var item in notaFiscalItems)
    item.ExibirDetalhes();

Console.ReadKey();