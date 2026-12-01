using desafio_sprint3.DTOs;
using desafio_sprint3.Models;

namespace desafio_sprint3.Services
{
    public interface IPedidoService
    {
        Task<PedidoResponseDto> CriarAsync(int usuarioId, PedidoCreateDto dto);
        Task<IEnumerable<PedidoResponseDto>> ListarTodosAsync();
        Task<IEnumerable<PedidoResponseDto>> ListarDoUsuarioAsync(int usuarioId);
        Task<PedidoResponseDto> ObterPorIdAsync(int id, int usuarioId, bool ehAdmin);
        Task<PedidoResponseDto> AtualizarStatusAsync(int id, StatusPedido novoStatus);
    }
}
