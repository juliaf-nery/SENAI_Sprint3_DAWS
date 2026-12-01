using desafio_sprint3.Data;
using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _db;

        public PedidoRepository(AppDbContext db)
        {
            _db = db;
        }

        private IQueryable<Pedido> ComDetalhes() =>
            _db.Pedidos
               .Include(p => p.Usuario)
               .Include(p => p.Itens)
               .ThenInclude(i => i.Produto);

        public Task<List<Pedido>> ListarAsync(int? usuarioId) =>
            ComDetalhes()
                .AsNoTracking()
                .Where(p => usuarioId == null || p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.Data)
                .ToListAsync();

        public Task<Pedido?> ObterPorIdAsync(int id) =>
            ComDetalhes().FirstOrDefaultAsync(p => p.Id == id);

        // Um único SaveChanges grava o pedido, os itens e a baixa de estoque dos produtos se na mesma transação algo falhar, nada é gravado.
        public async Task AdicionarAsync(Pedido pedido)
        {
            _db.Pedidos.Add(pedido);
            await _db.SaveChangesAsync();
        }

        public Task SalvarAsync() => _db.SaveChangesAsync();
    }
}
