using Loja.Models;

namespace Loja.Services.Sessao;

public interface ISessaoInterface
{
    void CriarSessao(UsuarioModel arg);
    void RemoverSessao();
    UsuarioModel BuscarSessao();
}
