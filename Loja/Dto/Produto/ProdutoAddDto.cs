using Loja.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Loja.Dto.Produto;

public class ProdutoAddDto
{
    [Required(ErrorMessage ="Digite o Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite a Marca")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione uma foto")]
    public IFormFile FotoFile { get; set; }

    public string? Foto { get; set; }

    [Required(ErrorMessage = "Digite o valor")]
    public double Valor { get; set; } = 1;

    [Required(ErrorMessage = "Digite a quantidade")]
    public int QtdEstoque { get; set; } = 1;

    [Required(ErrorMessage = "Selecione a categoria")]
    public int CategoriaId { get; set; }    
}
