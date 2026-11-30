using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace desafio_sprint3.Controllers
{
    [Route("api/[controller]")] //api/livros
    [ApiController]
    public class LivrosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetLivros()
        {
            var livrosFalsos = new List<string>
            {
                "O senhor dos Anéis",
                "Varity",
                "O Hobbit",
                "Menino do Pijama Listrado"
            };
            return Ok(livrosFalsos);
        }
    }
}
