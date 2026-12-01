using desafio_sprint3.DTOs;
using desafio_sprint3.Models;

namespace desafio_sprint3.Services
{
    public interface ITokenService
    {
        TokenDto GerarToken(Usuario usuario);
    }
}
