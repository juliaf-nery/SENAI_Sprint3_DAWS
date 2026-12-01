using desafio_sprint3.Data;
using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _db;

        public ProdutoRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Produto>> ListarAsync(int? categoriaId, bool somenteDisponiveis)
        {
            var consulta = _db.Produtos.AsNoTracking().Include(p => p.Categoria).AsQueryable();

            if (categoriaId.HasValue)
                consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);

            if (somenteDisponiveis)
                consulta = consulta.Where(p => p.Disponivel);

            return consulta.OrderBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome).ToListAsync();
        }

        public Task<Produto?> ObterPorIdAsync(int id) =>
            _db.Produtos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);

        // O PedidoService altera o estoque e salva tudo junto
        public Task<List<Produto>> ObterPorIdsAsync(List<int> ids) =>
            _db.Produtos.Where(p => ids.Contains(p.Id)).ToListAsync();

        public Task<bool> PossuiPedidosAsync(int id) =>
            _db.ItensPedido.AnyAsync(i => i.ProdutoId == id);

        public async Task AdicionarAsync(Produto produto)
        {
            _db.Produtos.Add(produto);
            await _db.SaveChangesAsync();
        }

        public Task SalvarAsync() => _db.SaveChangesAsync();

        public async Task RemoverAsync(Produto produto)
        {
            _db.Produtos.Remove(produto);
            await _db.SaveChangesAsync();
        }
    }
}
