namespace DesginPattern.FlyWeigth.Objeto;

public class Produto
{
    public string Codigo { get; }
    public string Descricao { get; }
    public string UnidadeDeMedida { get; }
    public decimal AliquotaIcms { get; }

    public Produto(string codigo, string descricao, string unidadeDeMedida, decimal aliquotaIcms)
    {
        Codigo = codigo;
        Descricao = descricao;
        UnidadeDeMedida = unidadeDeMedida;
        AliquotaIcms = aliquotaIcms;
    }

    public void ExibirInfoCompartilhada()
    {
        Console.WriteLine($"[Produto] {Codigo} - {Descricao}, UND: {UnidadeDeMedida}, ICMS: {AliquotaIcms}%");
    }
}