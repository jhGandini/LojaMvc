using Loja.Dto.Login;
using Loja.Services.Sessao;
using Loja.Services.Usuario;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Loja.Controllers;
public class LoginController : Controller
{
    private readonly IUsuarioInterface _usuario;
    private readonly ISessaoInterface _sessao;

    public LoginController(IUsuarioInterface usuario, ISessaoInterface sessao)
    {
        _usuario = usuario;
        _sessao = sessao;
    }


    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Sair()
    {
        _sessao.RemoverSessao();
        return RedirectToAction("Login", "Login");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Login");
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginUsuarioDto arg)
    {
        if (ModelState.IsValid)
        {
            var usuario = await _usuario.Login(arg);
            if(usuario == null) 
            {
                TempData["mensagemErro"] = "Usuário ou senha invalidos";
                return View(arg);
            }

            TempData["mensagemSucesso"] = "Usuário logado com sucesso!";
            return RedirectToAction("Index", "Home");
        }
        else
        {
            TempData["mensagemErro"] = "Usuário ou senha invalidos";
            return View(arg);
        }            
    }


    [HttpPost]
    public async Task<IActionResult> LoginCookie(LoginUsuarioDto model)
    {
        if (ModelState.IsValid)
        {            
            if (await _usuario.LoginCookie(model))
            {                
                return RedirectToAction("Index", "Home"); // Redirect to home page
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }
        return View(model);
    }
}
