using Loja.Data;
using Loja.Dto.Login;
using Loja.Dto.Produto;
using Loja.Dto.Usuario;
using Loja.Models;
using Loja.Services.Autenticacao;
using Loja.Services.Sessao;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Loja.Services.Usuario;

public class UsuarioService : IUsuarioInterface
{
    private readonly DataContext _context;
    private readonly IWebHostEnvironment _sistema;
    private readonly IAutenticacaoInterface _auth;
    private readonly ISessaoInterface _sessao;
    private readonly IHttpContextAccessor _ctx;

    public UsuarioService(DataContext context, IWebHostEnvironment sistema, IAutenticacaoInterface auth, ISessaoInterface sessao, IHttpContextAccessor ctx)
    {
        _context = context;
        _sistema = sistema;
        _auth = auth;
        _sessao = sessao;
        _ctx = ctx;
    }

    public async Task<List<UsuarioModel>> BuscarUsuarios()
    {
        try
        {
            var usuarios = await _context.Usuarios.Include(x => x.Endereco).ToListAsync();
            return usuarios;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<UsuarioModel> BuscarUsuarioById(int id)
    {
        try
        {
            var usuario = await _context.Usuarios.Include(x => x.Endereco).FirstOrDefaultAsync(x => x.Id.Equals(id));
            return usuario;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<UsuarioModel> Cadastrar(UsuarioAddDto arg)
    {
        try
        {            
            _auth.CriarSenhaHash(arg.Senha, out byte[] senhaHash, out byte[] senhaSalt);

            var model = new UsuarioModel
            {
                Nome = arg.Nome,
                Email = arg.Email,
                Cargo = arg.Cargo,                
                Endereco = new EnderecoModel
                {
                    Logradouro = arg.Logradouro,
                    Bairro = arg.Bairro,
                    Numero = arg.Numero,
                    CEP = arg.CEP,
                    Estado = arg.Estado,
                    Complemento = arg.Complemento
                },
                SenhaHash = senhaHash,
                SenhaSalt = senhaSalt
            };

            _context.Usuarios.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<bool> VerificaEmail(UsuarioAddDto arg)
    {
        try
        {
            return await _context.Usuarios.AnyAsync(x => x.Email.Equals(arg.Email));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }        
    }


    public async Task<UsuarioModel> Editar(UsuarioEditDto arg)
    {
        try
        {
            var usuario = await BuscarUsuarioById(arg.Id);

            //if(arg.Senha != null)
            //{
            //    _auth.NovaSenha(arg.Senha, usuario.SenhaHash, usuario.SenhaSalt, out bool novaSenha);
            //    if (!novaSenha)
            //    {
            //        _auth.CriarSenhaHash(arg.Senha, out byte[] senhaHash, out byte[] senhaSalt);
            //        usuario.SenhaHash = senhaHash;
            //        usuario.SenhaSalt = senhaSalt;
            //    }
            //}
            
            usuario.Nome = arg.Nome;
            usuario.Email = arg.Email;
            usuario.Cargo = arg.Cargo;
            usuario.Endereco.Logradouro = arg.Logradouro;
            usuario.Endereco.Bairro = arg.Bairro;
            usuario.Endereco.Numero = arg.Numero;
            usuario.Endereco.CEP = arg.CEP;
            usuario.Endereco.Estado = arg.Estado;
            usuario.Endereco.Complemento = arg.Complemento;
            usuario.DataAlteracao = DateTime.UtcNow;
                        
            _context.Update(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<UsuarioModel> Login(LoginUsuarioDto arg)
    {
        try
        {
            var usuarioBanco = await _context.Usuarios.Include( x => x.Endereco).FirstOrDefaultAsync(x => x.Email.Equals(arg.Email));
            if (usuarioBanco != null && _auth.ValidaSenha(arg.Senha, usuarioBanco.SenhaHash, usuarioBanco.SenhaSalt))
            {
                _sessao.CriarSessao(usuarioBanco);
                return usuarioBanco;                
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<bool> LoginCookie(LoginUsuarioDto arg)
    {
        try
        {
            var usuarioBanco = await _context.Usuarios.Include(x => x.Endereco).FirstOrDefaultAsync(x => x.Email.Equals(arg.Email));
            if (usuarioBanco != null && _auth.ValidaSenha(arg.Senha, usuarioBanco.SenhaHash, usuarioBanco.SenhaSalt))
            {
                var claims = new List<Claim>
                {
                    new Claim("Name", usuarioBanco.Nome),                    
                    new Claim("Email", usuarioBanco.Email),
                    new Claim("Cargo", usuarioBanco.Cargo.ToString()),               

                    // Add other claims as needed (e.g., roles)
                };

                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await _ctx.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    new AuthenticationProperties
                    {
                        IsPersistent = false//model.RememberMe // Persist cookie across browser sessions
                    });
                
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }        
    }
}
