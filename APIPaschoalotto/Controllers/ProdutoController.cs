using APIPaschoalotto.Data;
using APIPaschoalotto.Models;
using APIPaschoalotto.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIPaschoalotto.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutoController : ControllerBase
{

    private readonly ILogger<ProdutoController> _logger;
    private AppDbContext _context;

    public ProdutoController(ILogger<ProdutoController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }


  
    
    [Authorize]
    [HttpGet("/{nome}")]
    public async Task<IActionResult> Get(string nome)
    {
        var prodBuscado = await _context.Produtos.FirstAsync(prod => prod.Nome == nome);
        if (prodBuscado == null)
            return BadRequest("Produto não encontrado");
        return Ok(prodBuscado);
    }
    
   
    
    [Authorize]
    [HttpGet(Name = "Produto")]
    public async Task<ActionResult<List<Produto>>> GetAll()
    {
        var produtos = await _context.Produtos.ToListAsync();
        if (produtos == null)
            return BadRequest("Sem produtos");

        return Ok(produtos);
    }
    


    [Authorize]
    [HttpPost(Name = "Produto")]
    public async Task<IActionResult> Post(string nome, string? descricao, decimal preco, int quantidadeEstoque)
    {
        var novoProd = new Produto(nome, descricao, preco, quantidadeEstoque);
        
        await _context.Produtos.AddAsync(novoProd);
        await _context.SaveChangesAsync();
        return Ok(novoProd);
    }

    [Authorize]
    [HttpPut(Name = "Produto")]
    public async Task<IActionResult> Put(Guid id, string nome, string? descricao, decimal preco, int quantidadeEstoque)
    {
        var prodEncontrado = await _context.Produtos.SingleOrDefaultAsync<Produto>(p => p.Id == id);

        if (prodEncontrado != null)
        {
            prodEncontrado.AtualizarProduto(nome, descricao, preco, quantidadeEstoque);
            await _context.SaveChangesAsync();
            return Ok(prodEncontrado);
        }
        return BadRequest("Produto não encontrado");

    }

    [Authorize]
    [HttpDelete(Name = "Produto")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var prodEncontrado = await _context.Produtos.SingleOrDefaultAsync<Produto>(p => p.Id == id);
        
        if(prodEncontrado != null)
        {
            _context.Produtos.Remove(prodEncontrado);
            await _context.SaveChangesAsync();
            return Ok(prodEncontrado);
        }
        return BadRequest("Produto não encontrado");
        
    }

    


    

}
