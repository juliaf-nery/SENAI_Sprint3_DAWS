using desafio_sprint3.DTOs;

namespace desafio_sprint3.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoResponseDto>> ListarAsync(int? categoriaId, bool incluirIndisponiveis);
        Task<ProdutoResponseDto> ObterPorIdAsync(int id, bool incluirIndisponiveis);
        Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto);
        Task<ProdutoResponseDto> AtualizarAsync(int id, ProdutoUpdateDto dto);
        Task ExcluirAsync(int id);
    }
}
