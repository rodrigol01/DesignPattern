namespace DesginPattern.FlyWeigth.Objeto;

public class NotaFiscalItem
{
    public Produto Produto { get; }
    public int Quantidade { get; }
    public decimal PrecoUnitario { get; }

    public NotaFiscalItem(Produto produto, int quantidade, decimal precoUnitario)
    {
        Produto = produto;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }

    public void ExibirDetalhes()
    {
        Produto.ExibirInfoCompartilhada();
        Console.WriteLine($"   -> Qtd: {Quantidade}, Unitário: {PrecoUnitario:C}, Total: {(Quantidade * PrecoUnitario):C}");
    }
}