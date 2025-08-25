using ClosedXML.Excel;
using Loja.Filtros;
using Loja.Services.Produto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Loja.Controllers;

//[UsuarioLogado]
//[UsuarioLogadoAdmin]
//[Authorize(Roles ="admin")]
[Authorize(Policy = "RequireAdminClaim")]
public class EstoqueController : Controller
{
    private readonly IEstoqueInterface _estoque;    

    public EstoqueController(IProdutoInterface produto, IEstoqueInterface estoque)
    {        
        _estoque = estoque;
    }

    [HttpPost]
    public async Task<IActionResult> BaixarEstoque(int id)
    {
        var produto = await _estoque.BaixarEstoque(id);
        TempData["mensagemSucesso"] = "Compra reealizada com sucesso!";
        return RedirectToAction("Index","Home");
    }

    public async Task<IActionResult> Index(int id)
    {
        var baixas = await _estoque.ListagemRegistros();        
        return View(baixas);
    }

    public async Task<IActionResult> GerarRelatorio()
    {
        var baixas = await _estoque.ListagemRegistros();
        
        DataTable dataTable = new DataTable();
        dataTable.TableName = "Dados Vendas - Produtos";

        dataTable.Columns.Add("ProdutoId", typeof(int));
        dataTable.Columns.Add("Categoria", typeof(string));
        dataTable.Columns.Add("Data da Compra", typeof(DateOnly));
        dataTable.Columns.Add("Valor Total", typeof(double));
        
        if (baixas.Count > 0)
        {
            foreach (var i in baixas)
            {
                dataTable.Rows.Add(i.ProdutoId,i.CategoriaNome,i.DataCompra,i.Total);
            }            
        }

        using (XLWorkbook wb = new XLWorkbook())
        {
            wb.AddWorksheet(dataTable, "Dados Vendas");
            using (MemoryStream ms = new MemoryStream()) 
            {
                wb.SaveAs(ms);
                return File(ms.ToArray(),"application/vnd.openxmlformats-officedocument.spredsheetml.sheet","vendas.xlsx");
            }
        }
    }

        
}
