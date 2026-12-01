using desafio_sprint3.Models;

namespace desafio_sprint3.Repositories
{
    public interface IPedidoRepository
    {
        Task<List<Pedido>> ListarAsync(int? usuarioId);
        Task<Pedido?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Pedido pedido);
        Task SalvarAsync();
    }
}
