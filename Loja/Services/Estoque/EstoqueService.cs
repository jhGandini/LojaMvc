using Loja.Data;
using Loja.Dto.Produto;
using Loja.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Loja.Services.Produto;

public class EstoqueService : IEstoqueInterface
{
    private readonly DataContext _context;
    private readonly IProdutoInterface _produto;
    public EstoqueService(DataContext context, IProdutoInterface produto)
    {
        _context = context;        
        _produto = produto;
    }

    public async Task<ProdutoBaixadoModel> BaixarEstoque(int id)
    {
        try
        {
            var produto = await _produto.BuscarProdutosById(id);
            if (produto.QtdEstoque > 0)
            {
                produto.QtdEstoque--;
            }

            var baixa = new ProdutoBaixadoModel() { ProdutoModelId = id };

            _context.Update(produto);
            _context.ProdutosBaixados.Add(baixa);

            await _context.SaveChangesAsync();
            return baixa;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<List<RegistroProdutoModel>> ListagemRegistros()
    {
        try
        {
            var baixados = from c in await _context.ProdutosBaixados
                                .Include(x => x.Produto)
                                .Include(x => x.Produto.Categoria).ToListAsync()
                           group c by new { c.Produto.CategoriaId, c.DataBaixa } into total
                           select new RegistroProdutoModel
                           {
                               ProdutoId = total.First().Produto.Categoria.Id,
                               CategoriaNome = total.First().Produto.Categoria.Nome,
                               DataCompra = total.First().DataBaixa,
                               Total = total.Sum(c => c.Produto.Valor)
                           };


            //var baixados = await _context.ProdutosBaixados
            //                    .Include(x => x.Produto)
            //                    .Include(x => x.Produto.Categoria)
            //                    .GroupBy(x => new { x.Produto.CategoriaId, x.DataBaixa })
            //                    .Select(total => new RegistroProdutoModel
            //                    {
            //                        ProdutoId = total.First().Produto.Categoria.Id,
            //                        CategoriaNome = total.First().Produto.Categoria.Nome,
            //                        DataCompra = total.First().DataBaixa,
            //                        Total = total.Sum(c => c.Produto.Valor)
            //                    })
            //                    .ToListAsync();                                
                           
            return baixados.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

}
