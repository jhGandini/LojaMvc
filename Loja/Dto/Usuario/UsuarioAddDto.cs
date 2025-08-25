using Loja.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Loja.Dto.Usuario;

public class UsuarioAddDto
{
    [Required(ErrorMessage = "Digite o Nome")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Digite o E-Mail")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Selecione o Cargo")]
    public CargoEnum Cargo { get; set; }

    [Required(ErrorMessage = "Digite o CEP")]
    public string CEP { get; set; }

    [Required(ErrorMessage = "Digite o Estado")]
    public string Estado { get; set; }

    [Required(ErrorMessage = "Digite o Logradouro")]
    public string Logradouro { get; set; }

    [Required(ErrorMessage = "Digite o Numero")]
    public string Numero { get; set; }

    [Required(ErrorMessage = "Digite o Bairro")]
    public string Bairro { get; set; }        
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Digite a Senha")]
    public string Senha { get; set; }

    [Required(ErrorMessage = "Digite a Confirmação")]
    [Compare("Senha",ErrorMessage = "As senhas devem ser iguais")]
    public string ConfirmarSenha { get; set; }
}
