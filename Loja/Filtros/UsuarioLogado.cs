using Loja.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Loja.Filtros;

public class UsuarioLogado : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var usuario = context.HttpContext.Session.GetString("usuarioSessao");
        if (string.IsNullOrEmpty(usuario))
        {
            context.HttpContext.Response.Redirect("/Login");
        }
        else
        {
            var model = System.Text.Json.JsonSerializer.Deserialize<UsuarioModel>(usuario);
            if (usuario == null)
            {
                context.HttpContext.Response.Redirect("/Login");
            }

        }
        base.OnActionExecuting(context);
    }
}
