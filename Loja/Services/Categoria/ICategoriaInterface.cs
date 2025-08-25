using Loja.Models;

namespace Loja.Services.Categoria;

public interface ICategoriaInterface
{
    Task<List<CategoriaModel>> BuscarCategorias();
}
