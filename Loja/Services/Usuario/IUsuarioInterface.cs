using Loja.Dto.Login;
using Loja.Dto.Produto;
using Loja.Dto.Usuario;
using Loja.Models;

namespace Loja.Services.Usuario;

public interface IUsuarioInterface
{
    Task<List<UsuarioModel>> BuscarUsuarios();    
    Task<UsuarioModel> BuscarUsuarioById(int id);
    Task<bool> VerificaEmail(UsuarioAddDto arg);
    Task<UsuarioModel> Cadastrar(UsuarioAddDto arg);
    Task<UsuarioModel> Editar(UsuarioEditDto arg);

    Task<UsuarioModel> Login(LoginUsuarioDto arg);

    Task<bool> LoginCookie(LoginUsuarioDto arg);
}
