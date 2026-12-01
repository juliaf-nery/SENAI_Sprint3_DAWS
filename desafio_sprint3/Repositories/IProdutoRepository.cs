using desafio_sprint3.Models;

namespace desafio_sprint3.Repositories
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> ListarAsync(int? categoriaId, bool somenteDisponiveis);
        Task<Produto?> ObterPorIdAsync(int id);
        Task<List<Produto>> ObterPorIdsAsync(List<int> ids);
        Task<bool> PossuiPedidosAsync(int id);
        Task AdicionarAsync(Produto produto);
        Task SalvarAsync();
        Task RemoverAsync(Produto produto);
    }
}
