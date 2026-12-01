using desafio_sprint3.DTOs;
using desafio_sprint3.Extensions;
using desafio_sprint3.Models;
using desafio_sprint3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace desafio_sprint3.Controllers
{
    // Pedidos da lanchonete
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _service;

        public PedidosController(IPedidoService service)
        {
            _service = service;
        }

        // Cria um pedido (Cliente)
        [HttpPost]
        [Authorize(Roles = Perfis.Cliente)]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Criar([FromBody] PedidoCreateDto dto)
        {
            var pedido = await _service.CriarAsync(User.ObterUsuarioId(), dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
        }

        // Lista os pedidos do cliente logado (histórico)
        [HttpGet("meus")]
        [Authorize(Roles = Perfis.Cliente)]
        [ProducesResponseType(typeof(IEnumerable<PedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ListarMeus() =>
            Ok(await _service.ListarDoUsuarioAsync(User.ObterUsuarioId()));

        // Lista todos os pedidos (Admin)
        [HttpGet]
        [Authorize(Roles = Perfis.Admin)]
        [ProducesResponseType(typeof(IEnumerable<PedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ListarTodos() => Ok(await _service.ListarTodosAsync());

        // Busca um pedido. O cliente só consegue ver o próprio
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id) =>
            Ok(await _service.ObterPorIdAsync(id, User.ObterUsuarioId(), User.EhAdmin()));

        // Altera o status do pedido (Admin). Cancelar devolve os itens ao estoque
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = Perfis.Admin)]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AtualizarStatus(int id, [FromBody] StatusPedidoDto dto) =>
            Ok(await _service.AtualizarStatusAsync(id, dto.Status!.Value));
    }
}
