using desafio_sprint3.DTOs;

namespace desafio_sprint3.Services
{
    public interface IUsuarioService
    {
        Task<TokenDto> RegistrarAsync(RegistroDto dto);
        Task<TokenDto> LoginAsync(LoginDto dto);
    }
}
