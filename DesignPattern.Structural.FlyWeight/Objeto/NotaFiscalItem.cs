namespace DesginPattern.FlyWeigth.Objeto;

public class NotaFiscalItem(Produto produto, int quantidade, decimal precoUnitario)
{
    public Produto Produto { get; } = produto;
    public int Quantidade { get; } = quantidade;
    public decimal PrecoUnitario { get; } = precoUnitario;

    public void ExibirDetalhes()
    {
        Produto.ExibirInfoCompartilhada();
        Console.WriteLine($"   -> Qtd: {Quantidade}, Unitário: {PrecoUnitario:C}, Total: {(Quantidade * PrecoUnitario):C}");
    }
}