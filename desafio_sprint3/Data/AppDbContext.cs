using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Data
{
    public class AppDbContext : DbContext
    {
        // Recebe as opções de configuração do banco
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(e =>
            {
                e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Produto>(e =>
            {
                e.Property(p => p.Nome).IsRequired().HasMaxLength(100);
                e.Property(p => p.Descricao).IsRequired().HasMaxLength(255);
                e.Property(p => p.Preco).HasPrecision(10, 2);

                // Não deixa apagar uma categoria que tenha produtos
                e.HasOne(p => p.Categoria)
                 .WithMany(c => c.Produtos)
                 .HasForeignKey(p => p.CategoriaId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Produtos_Preco", "Preco > 0");
                    t.HasCheckConstraint("CK_Produtos_Estoque", "Estoque >= 0");
                });
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.Property(u => u.Nome).IsRequired().HasMaxLength(100);
                e.Property(u => u.Email).IsRequired().HasMaxLength(255);
                e.Property(u => u.SenhaHash).IsRequired().HasMaxLength(255);
                e.Property(u => u.Perfil).IsRequired().HasMaxLength(20);

                // E-mail não pode se repetir - É único
                e.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Pedido>(e =>
            {
                e.Property(p => p.ValorTotal).HasPrecision(10, 2);

                e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

                // Usuario 1:N Pedido
                e.HasOne(p => p.Usuario)
                 .WithMany(u => u.Pedidos)
                 .HasForeignKey(p => p.UsuarioId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ItemPedido>(e =>
            {
                e.Property(i => i.PrecoUnitario).HasPrecision(10, 2);

                // Pedido 1:N ItemPedido
                e.HasOne(i => i.Pedido)
                 .WithMany(p => p.Itens)
                 .HasForeignKey(i => i.PedidoId)
                 .OnDelete(DeleteBehavior.Restrict);

                // Produto 1:N ItemPedido 
                e.HasOne(i => i.Produto)
                 .WithMany()
                 .HasForeignKey(i => i.ProdutoId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.ToTable(t => t.HasCheckConstraint("CK_ItensPedido_Quantidade", "Quantidade > 0"));
            });
        }
    }
}
