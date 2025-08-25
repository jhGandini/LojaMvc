using Loja.Dto.Produto;
using Loja.Models;

namespace Loja.Services.Produto;

public interface IEstoqueInterface
{
    Task<ProdutoBaixadoModel> BaixarEstoque(int id);
    Task<List<RegistroProdutoModel>> ListagemRegistros();
}
