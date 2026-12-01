using desafio_sprint3.DTOs;
using desafio_sprint3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace desafio_sprint3.Controllers
{
    // Cadastro e login de usuários (gera o token JWT)
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarios;

        public AuthController(IUsuarioService usuarios)
        {
            _usuarios = usuarios;
        }

        // Cria uma conta de cliente e já devolve o token
        [HttpPost("registro")]
        [ProducesResponseType(typeof(TokenDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Registrar([FromBody] RegistroDto dto)
        {
            var token = await _usuarios.RegistrarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, token);
        }

        // Autentica com e-mail e senha e devolve o token JWT
        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _usuarios.LoginAsync(dto);
            return Ok(token);
        }
    }
}
