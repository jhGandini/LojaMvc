namespace Loja.Services.Autenticacao;

public interface IAutenticacaoInterface
{
    void CriarSenhaHash(string senha, out byte[] senhaHash, out byte[] senhaSalt);
    bool ValidaSenha(string novaSenha, byte[] senha, byte[] senhaSalt);
}
