using desafio_sprint3.DTOs;
using desafio_sprint3.Extensions;
using desafio_sprint3.Models;
using desafio_sprint3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace desafio_sprint3.Controllers
{
    // Itens do cardápio
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutosController(IProdutoService service)
        {
            _service = service;
        }

        // Lista produtos (opcionalmente filtrando por categoria). Os clientes só vê os disponíveis
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ProdutoResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Listar([FromQuery] int? categoriaId) =>
            Ok(await _service.ListarAsync(categoriaId, User.EhAdmin()));

        // Busca um produto pelo Id
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ProdutoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id) =>
            Ok(await _service.ObterPorIdAsync(id, User.EhAdmin()));

        // Cadastra um produto (Admin)
        [HttpPost]
        [Authorize(Roles = Perfis.Admin)]
        [ProducesResponseType(typeof(ProdutoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Criar([FromBody] ProdutoCreateDto dto)
        {
            var criado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }

        // Atualiza um produto (Admin)
        [HttpPut("{id:int}")]
        [Authorize(Roles = Perfis.Admin)]
        [ProducesResponseType(typeof(ProdutoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoUpdateDto dto) =>
            Ok(await _service.AtualizarAsync(id, dto));

        // Exclui um produto que nunca foi vendido (Admin).
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Perfis.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Excluir(int id)
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
    }
}
