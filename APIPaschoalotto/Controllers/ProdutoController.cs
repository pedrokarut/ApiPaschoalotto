using APIPaschoalotto.Data;
using APIPaschoalotto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIPaschoalotto.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutoController : ControllerBase
{

    private readonly ILogger<ProdutoController> _logger;
    private List<Produto> _produtos;
    private AppDbContext _context = new AppDbContext();

    public ProdutoController(ILogger<ProdutoController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "Produto")]
    public async Task<Produto> Get(string nome)
    {
        var prodBuscado = await _context.Produtos.FirstAsync(prod => prod.Nome == nome);
        return prodBuscado;
    }

    

    [HttpPost(Name = "Produto")]
    public async void Post(string nome, string? descricao, decimal preco, int quantidadeEstoque)
    {
        var novoProd = new Produto(nome, descricao, preco, quantidadeEstoque);
        
        await _context.Produtos.AddAsync(novoProd);
        await _context.SaveChangesAsync();
    }

    [HttpPut(Name = "Produto")]
    public async void Put(Guid id, string nome, string? descricao, decimal preco, int quantidadeEstoque)
    {
        var prodEncontrado = await _context.Produtos.SingleOrDefaultAsync<Produto>(p => p.Id == id);

        if (prodEncontrado != null)
        {
            prodEncontrado.AtualizarProduto(nome, descricao, preco, quantidadeEstoque);
            await _context.SaveChangesAsync();
        }
        
    }

    [HttpDelete(Name = "Produto")]
    public async void Delete(Guid id)
    {
        var prodEncontrado = await _context.Produtos.SingleOrDefaultAsync<Produto>(p => p.Id == id);
        _context.Produtos.Remove(prodEncontrado);
        await _context.SaveChangesAsync();
    }

    


    

}
