using Loja.Models;
using Loja.Models.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Loja.Filtros;

public class UsuarioLogadoAdmin : ActionFilterAttribute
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
            if (model.Cargo == CargoEnum.Cliente)
            {
                context.HttpContext.Response.Redirect("/Home/index");
            }
        }
        base.OnActionExecuting(context);
    }
}
