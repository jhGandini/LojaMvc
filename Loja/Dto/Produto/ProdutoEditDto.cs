namespace Loja.Dto.Produto;

public class ProdutoEditDto : ProdutoAddDto
{
    public int Id { get; set; }
    public new IFormFile? FotoFile { get; set; }
}
