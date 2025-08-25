using Loja.Filtros;
using Loja.Services.Categoria;
using Loja.Services.Produto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Loja.Controllers;

//[UsuarioLogado]
[Authorize]
public class HomeController : Controller
{
    private readonly IProdutoInterface _produto;

    public HomeController(IProdutoInterface produto)
    {
        _produto = produto;
    }        

    public async Task<IActionResult> Index(string? arg)
    {
        var produtos = await _produto.BuscarProdutosFiltro(arg);
        return View(produtos);
    }

    public async Task<IActionResult> Detalhe(int id)
    {
        var produtos = await _produto.BuscarProdutosById(id);
        return View(produtos);
    }
}
