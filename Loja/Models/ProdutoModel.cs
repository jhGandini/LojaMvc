using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Loja.Models;

public class ProdutoModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Foto { get; set; } = string.Empty;
    public double Valor { get; set; }
    public int QtdEstoque { get; set; }
    public int CategoriaId { get; set; }

    [ValidateNever]
    public CategoriaModel? Categoria { get; set; }
}
