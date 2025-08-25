using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Loja.Models;

public class ProdutoBaixadoModel
{
    public int Id { get; set; }
    public int ProdutoModelId { get; set; }
    public DateOnly DataBaixa { get; set; } = new DateOnly();

    [ValidateNever]
    public ProdutoModel Produto { get; set; }
}
