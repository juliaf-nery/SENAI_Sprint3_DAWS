using desafio_sprint3.Data;
using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Repositories
{ 
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _db;

        public CategoriaRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Categoria>> ListarAsync() =>
            _db.Categorias.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();

        public Task<Categoria?> ObterPorIdAsync(int id) =>
            _db.Categorias.FirstOrDefaultAsync(c => c.Id == id);

        public Task<bool> NomeExisteAsync(string nome, int? ignorarId = null) =>
            _db.Categorias.AnyAsync(c => c.Nome == nome && (ignorarId == null || c.Id != ignorarId));

        public Task<bool> PossuiProdutosAsync(int id) =>
            _db.Produtos.AnyAsync(p => p.CategoriaId == id);

        public async Task AdicionarAsync(Categoria categoria)
        {
            _db.Categorias.Add(categoria);
            await _db.SaveChangesAsync();
        }

        public Task SalvarAsync() => _db.SaveChangesAsync();

        public async Task RemoverAsync(Categoria categoria)
        {
            _db.Categorias.Remove(categoria);
            await _db.SaveChangesAsync();
        }
    }
}
