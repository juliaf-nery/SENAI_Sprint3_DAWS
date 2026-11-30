using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Data
{
    public class AppDbContext : DbContext
    {
        // constructor para receber as opções de configuração do banco de dados
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        // propriedade que representa a tabela de livros no banco de dados
        public DbSet<Livro> Livros { get; set;  } 
    }
}
