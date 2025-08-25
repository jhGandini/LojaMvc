using Loja.Dto.Produto;
using Loja.Filtros;
using Loja.Services.Categoria;
using Loja.Services.Produto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loja.Controllers;

//[UsuarioLogado]
[Authorize]
public class ProdutoController : Controller
{        

    private readonly IProdutoInterface _produto;
    private readonly ICategoriaInterface _categoria;

    public ProdutoController(IProdutoInterface produto, ICategoriaInterface categoria)
    {
        _produto = produto;
        _categoria = categoria;
    }

    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> IndexAsync()
    {
        return View(await _produto.BuscarProdutos());
    }

    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> CadastrarAsync()
    {
        await CarregarBagCategorias();
        return View();
    }

    [HttpPost]
    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> CadastrarAsync(ProdutoAddDto arg)
    {
        if (ModelState.IsValid) 
        {
            var produto = await _produto.Cadastrar(arg);
            TempData["mensagemSucesso"] = "Produto cadastrado com sucesso";
            return RedirectToAction("index","Produto");
        }
        else
        {
            await CarregarBagCategorias();
            TempData["mensagemErro"] = "Ocorreu algum erro no processo";
            return View(arg);
        }            
    }

    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> EditarAsync(int id)
    {
        await CarregarBagCategorias();
        var produto = await _produto.BuscarProdutosById(id);

        var produtoDto = new ProdutoEditDto
        {
            CategoriaId = produto.Categoria.Id,
            Foto = produto.Foto,
            Id = produto.Id,
            Marca = produto.Marca,
            Nome = produto.Nome,
            QtdEstoque = produto.QtdEstoque,
            Valor = produto.Valor   
        };

        return View(produtoDto);
    }

    [HttpPost]
    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> EditarAsync(ProdutoEditDto arg)
    {
        if (ModelState.IsValid)
        {
            var produto = await _produto.Editar(arg);
            TempData["mensagemSucesso"] = "Produto editado com sucesso";
            return RedirectToAction("index", "Produto");
        }
        else
        {
            await CarregarBagCategorias();
            TempData["mensagemErro"] = "Ocorreu algum erro no processo";
            return View(arg);
        }
    }

    //[UsuarioLogadoAdmin]
    [Authorize(Policy = "RequireAdminClaim")]
    public async Task<IActionResult> RemoverAsync(int id)
    {            
        var produto = await _produto.Remover(id);
        return RedirectToAction("Index","Produto");
    }

    private async Task CarregarBagCategorias() 
    {
        ViewBag.Categorias = await _categoria.BuscarCategorias();
    }
}
