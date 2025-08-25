using Loja.Data;
using Loja.Dto.Produto;
using Loja.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Loja.Services.Produto;

public class ProdutoService : IProdutoInterface
{
    private readonly DataContext _context;
    private readonly IWebHostEnvironment _sistema;
    public ProdutoService(DataContext context, IWebHostEnvironment sistema)
    {
        _context = context;
        _sistema = sistema;
    }

    public async Task<List<ProdutoModel>> BuscarProdutos()
    {
        try
        {
            return await _context.Produtos.Include(x => x.Categoria).ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<ProdutoModel> BuscarProdutosById(int id)
    {
        try
        {
            var produto = await _context.Produtos.Include(x => x.Categoria).FirstOrDefaultAsync(x => x.Id.Equals(id));
            return produto;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<List<ProdutoModel>> BuscarProdutosFiltro(string? arg)
    {
        try
        {
            var query = _context.Produtos.Include(x => x.Categoria).AsQueryable();
            if (arg != null)
            {
                query = query.Where(x => x.Nome.Contains(arg) || x.Marca.Contains(arg));
            }

            return await query.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<ProdutoModel> Cadastrar(ProdutoAddDto arg)
    {
        try
        {
            var caminmhoImagem = await GerarCaminhoArquivo(arg.FotoFile);

            var model = new ProdutoModel
            {
                CategoriaId = arg.CategoriaId,
                Foto = caminmhoImagem,
                Marca = arg.Marca,
                Nome = arg.Nome,
                QtdEstoque = arg.QtdEstoque,
                Valor = arg.Valor
            };

            _context.Produtos.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<ProdutoModel> Editar(ProdutoEditDto arg)
    {
        try
        {
            var produto = await BuscarProdutosById(arg.Id);            
                        
            produto.CategoriaId = arg.CategoriaId;            
            produto.Marca = arg.Marca;
            produto.Nome = arg.Nome;
            produto.QtdEstoque = arg.QtdEstoque;
            produto.Valor = arg.Valor;

            if (arg.FotoFile != null)
            {
                RemoverImagem(arg.Foto);

                var caminmhoImagem = await GerarCaminhoArquivo(arg.FotoFile);
                produto.Foto = caminmhoImagem;
            }

            _context.Update(produto);
            await _context.SaveChangesAsync();

            return produto;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<ProdutoModel> Remover(int id)
    {
        try
        {
            var produto = await BuscarProdutosById(id);

            RemoverImagem(produto.Foto);

            _context.Remove(produto);
            await _context.SaveChangesAsync();
            return produto;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    private async Task<string> GerarCaminhoArquivo(IFormFile file)
    {
        var codigoUnico = Guid.NewGuid().ToString();
        var nomeCaminhoImagem = file.FileName.Replace(" ","").ToLower() +  codigoUnico + ".png";

        var caminhoParaSalvar = _sistema.WebRootPath + "\\imagens\\";

        if (!Directory.Exists(caminhoParaSalvar))
        {
            Directory.CreateDirectory(caminhoParaSalvar);
        }

        using (var stream = File.Create(caminhoParaSalvar + nomeCaminhoImagem)) 
        { 
            await file.CopyToAsync(stream);
        }

        return nomeCaminhoImagem;
    }

    private void RemoverImagem(string nome)
    {
        var imagemAntiga = _sistema.WebRootPath + "\\imagens\\" + nome;
        if (File.Exists(imagemAntiga))
        {
            File.Delete(imagemAntiga);
        }
    }
}
