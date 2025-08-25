using Loja.Dto.Produto;
using Loja.Dto.Usuario;
using Loja.Filtros;
using Loja.Models;
using Loja.Services.Usuario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loja.Controllers;

//[UsuarioLogado]
//[UsuarioLogadoAdmin]
[Authorize(Policy = "RequireAdminClaim")]
public class UsuarioController : Controller
{
    private readonly IUsuarioInterface _usuarioInterface;

    public UsuarioController(IUsuarioInterface usuarioInterface)
    {
        _usuarioInterface = usuarioInterface;
    }

    public async Task<IActionResult> IndexAsync()
    {
        var usuarios = await _usuarioInterface.BuscarUsuarios();
        return View(usuarios);
    }

    public IActionResult Cadastrar()
    {        
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CadastrarAsync(UsuarioAddDto arg)
    {
        if (ModelState.IsValid)
        {
            if (await _usuarioInterface.VerificaEmail(arg))
            {
                TempData["mensagemErro"] = "O email informado já existe";
                return View(arg);
            }
            
            var produto = await _usuarioInterface.Cadastrar(arg);
            TempData["mensagemSucesso"] = "Usuario cadastrado com sucesso";
            return RedirectToAction("index", "Usuario");
        }
        else
        {            
            TempData["mensagemErro"] = "Ocorreu algum erro no processo";
            return View(arg);
        }
    }

    public async Task<IActionResult> EditarAsync(int id)
    {
        var usuario = await _usuarioInterface.BuscarUsuarioById(id);
        
        var usuarioDto = new UsuarioEditDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Cargo = usuario.Cargo,            
            Logradouro = usuario.Endereco.Logradouro,
            Bairro = usuario.Endereco.Bairro,
            Numero = usuario.Endereco.Numero,
            CEP = usuario.Endereco.CEP,
            Estado = usuario.Endereco.Estado,
            Complemento = usuario.Endereco.Complemento,        
            //SenhaHash = usuario.SenhaHash,
            //SenhaSalt = usuario.SenhaSalt
        };

        return View(usuarioDto);
    }

    [HttpPost]
    public async Task<IActionResult> EditarAsync(UsuarioEditDto arg)
    {
        if (ModelState.IsValid)
        {
            var produto = await _usuarioInterface.Editar(arg);
            TempData["mensagemSucesso"] = "Usuário editado com sucesso";
            return RedirectToAction("index", "Usuario");
        }
        else
        {            
            TempData["mensagemErro"] = "Ocorreu algum erro no processo";
            return View(arg);
        }
    }
}
