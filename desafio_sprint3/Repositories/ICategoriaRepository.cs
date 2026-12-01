using desafio_sprint3.Models;

namespace desafio_sprint3.Repositories
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ListarAsync();
        Task<Categoria?> ObterPorIdAsync(int id);
        Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
        Task<bool> PossuiProdutosAsync(int id);
        Task AdicionarAsync(Categoria categoria);
        Task SalvarAsync();
        Task RemoverAsync(Categoria categoria);
    }
}
