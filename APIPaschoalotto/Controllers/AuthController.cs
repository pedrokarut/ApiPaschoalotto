using APIPaschoalotto.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace APIPaschoalotto.Controllers
{
    public class AuthController : Controller
    {
        [HttpPost]
        [Route("api/v1/auth")]
        public IActionResult Auth(string u, string s)
        {
            if(u == "teste" && s == "teste")
            {
                var token = TokenService.GenerateToken(s);
                return Ok(token);
            }

            return BadRequest("usuário inválido");
        }
    }
}
