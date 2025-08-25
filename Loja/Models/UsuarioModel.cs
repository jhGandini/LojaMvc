using Loja.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json.Serialization;

namespace Loja.Models;

public class UsuarioModel
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public byte[] SenhaHash { get; set; }
    public byte[] SenhaSalt { get; set; }
    public CargoEnum Cargo { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    

    [ValidateNever]
    [JsonIgnore]
    public EnderecoModel Endereco { get; set; }
}
