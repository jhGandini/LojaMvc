using Loja.Models;

namespace Loja.Services.Sessao;

public class SessaoService : ISessaoInterface
{
    private readonly IHttpContextAccessor _ctx;

    public SessaoService(IHttpContextAccessor ctx)
    {
        _ctx = ctx;
    }

    public UsuarioModel BuscarSessao()
    {
        string sessao = _ctx.HttpContext.Session.GetString("usuarioSessao");
        if (string.IsNullOrEmpty(sessao)) return null;
        return System.Text.Json.JsonSerializer.Deserialize<UsuarioModel>(sessao);
    }

    public void CriarSessao(UsuarioModel arg)
    {
        string usuarioJson = System.Text.Json.JsonSerializer.Serialize(arg);
        _ctx.HttpContext.Session.SetString("usuarioSessao", usuarioJson);
    }

    public void RemoverSessao()
    {
        _ctx.HttpContext.Session.Remove("usuarioSessao");
    }
}
