using APIPaschoalotto.Models;
using Microsoft.AspNetCore.Mvc;

namespace APIPaschoalotto.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutoController : ControllerBase
{

    private readonly ILogger<ProdutoController> _logger;
    private List<Produto> _produtos;

    public ProdutoController(ILogger<ProdutoController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "Produto")]
    public Produto Get()
    {
        return new Produto("Pedro", "Teste", 12,1);
    }

    

}
