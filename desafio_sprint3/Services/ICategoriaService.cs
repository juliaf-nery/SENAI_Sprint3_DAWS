using desafio_sprint3.DTOs;

namespace desafio_sprint3.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaResponseDto>> ListarAsync();
        Task<CategoriaResponseDto> ObterPorIdAsync(int id);
        Task<CategoriaResponseDto> CriarAsync(CategoriaCreateDto dto);
        Task<CategoriaResponseDto> AtualizarAsync(int id, CategoriaUpdateDto dto);
        Task ExcluirAsync(int id);
    }
}
