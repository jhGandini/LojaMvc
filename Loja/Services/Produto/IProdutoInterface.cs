using Loja.Dto.Produto;
using Loja.Models;

namespace Loja.Services.Produto;

public interface IProdutoInterface
{
    Task<List<ProdutoModel>> BuscarProdutos();
    Task<List<ProdutoModel>> BuscarProdutosFiltro(string? arg);    
    Task<ProdutoModel> BuscarProdutosById(int id);
    Task<ProdutoModel> Cadastrar(ProdutoAddDto arg);
    Task<ProdutoModel> Editar(ProdutoEditDto arg);
    Task<ProdutoModel> Remover(int id);
}
