using desafio_sprint3.Models;

namespace desafio_sprint3.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<bool> EmailExisteAsync(string email);
        Task AdicionarAsync(Usuario usuario);
    }
}
