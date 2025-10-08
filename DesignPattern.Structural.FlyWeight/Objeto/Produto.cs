namespace DesginPattern.FlyWeigth.Objeto;

public class Produto(string codigo, string descricao, string unidadeDeMedida, decimal aliquotaIcms)
{
    public string Codigo { get; } = codigo;
    public string Descricao { get; } = descricao;
    public string UnidadeDeMedida { get; } = unidadeDeMedida;
    public decimal AliquotaIcms { get; } = aliquotaIcms;

    public void ExibirInfoCompartilhada()
    {
        Console.WriteLine($"[Produto] {Codigo} - {Descricao}, UND: {UnidadeDeMedida}, ICMS: {AliquotaIcms}%");
    }
}