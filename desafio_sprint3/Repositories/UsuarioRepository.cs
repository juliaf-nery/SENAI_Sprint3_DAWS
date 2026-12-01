using desafio_sprint3.Data;
using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _db;

        public UsuarioRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Usuario?> ObterPorEmailAsync(string email) =>
            _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

        public Task<bool> EmailExisteAsync(string email) =>
            _db.Usuarios.AnyAsync(u => u.Email == email);

        public async Task AdicionarAsync(Usuario usuario)
        {
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();
        }
    }
}
