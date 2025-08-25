namespace Loja.Models;

public class RegistroProdutoModel
{
    public int ProdutoId { get; set; }
    public string CategoriaNome { get; set; }
    public double Total { get; set; }
    public DateOnly DataCompra { get; set; }
    public Double TotalGeral { get; set; }
}
