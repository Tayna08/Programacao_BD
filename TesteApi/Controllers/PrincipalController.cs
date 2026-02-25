using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TesteApi.Controllers
{
    [Route("/")] // Nome da Rota
    [ApiController]
    public class PrincipalController : ControllerBase
    {
        public PrincipalController()
        {

        }
        [HttpGet()] //Aqui a rota começa com a / (que foi informado acima)

        public ActionResult Inicial()
        {
            return Ok(new { status = "up" });
        }

        [HttpGet("info")] //Aqui estou redirecionando "uma nova rota"
        public ActionResult Info()
        {
            return Ok(new { status = "Tayná C. Gomes" });
        }

        [HttpPost("login")]

        public ActionResult Login([FromBody]Usuario _usuario)
        {
            return Ok(_usuario);
        }

    }
}
