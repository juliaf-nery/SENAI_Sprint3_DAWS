using desafio_sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_sprint3.Data
{ 
    // Executa na inicialização da API, depois que as migrations foram aplicadas
    public static class DbSeeder
    {
        public static async Task SemearAsync(IServiceProvider servicos)
        {
            var db = servicos.GetRequiredService<AppDbContext>();
            var log = servicos.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            try
            {
                if (!await db.Database.CanConnectAsync())
                {
                    log.LogWarning("Não foi possível conectar ao banco. Verifique a connection string no appsettings.json.");
                    return;
                }

                if (!await db.Categorias.AnyAsync())
                {
                    db.Categorias.AddRange(
                        new Categoria
                        {
                            Nome = "Tortas Doces",
                            Produtos =
                            {
                                new Produto { Nome = "Torta de Floresta Negra", Descricao = "Camadas macias de bolo de chocolate com recheio cremoso de chantilly", Preco = 18.00m, Estoque = 12 },
                                new Produto { Nome = "Torta de Limão", Descricao = "Refrescante creme de limão e a doçura do merengue tostado por cima", Preco = 15.00m, Estoque = 10 },
                                new Produto { Nome = "Torta de Pudim", Descricao = "Torta doce com a cremosidade inconfundível e finalizada com uma generosa calda de caramelo", Preco = 16.50m, Estoque = 15 }
                            }
                        },
                        new Categoria
                        {
                            Nome = "Tortas Salgadas",
                            Produtos =
                            {
                                new Produto { Nome = "Torta de Carne com Banana da Terra", Descricao = "Camadas definidas que revelam o dourado da banana", Preco = 16.50m, Estoque = 15 },
                                new Produto { Nome = "Torta de Frango com Quatro Queijos", Descricao = "Recheio super cremoso de frango desfiado", Preco = 16.50m, Estoque = 12 },
                                new Produto { Nome = "Torta de Queijo e Presunto", Descricao = "Massa leve e macia recheada com camadas fartas de presunto e queijo", Preco = 16.50m, Estoque = 9 }
                            }
                        },
                        new Categoria
                        {
                            Nome = "Bebidas",
                            Produtos =
                            {
                                new Produto { Nome = "Suco de Morango", Descricao = "Leve e equilibrado entre o doce e o levemente ácido da fruta", Preco = 8.50m, Estoque = 15 },
                                new Produto { Nome = "Suco de Limão", Descricao = "Uma bebida cítrica, refrescante e ácida", Preco = 15.00m, Estoque = 12 },
                                new Produto { Nome = "Água Mineral", Descricao = "Sem gás", Preco = 5.00m, Estoque = 10 }
                            }
                        });
                    await db.SaveChangesAsync();
                    log.LogInformation("Categorias e produtos iniciais criados.");
                }

                if (!await db.Usuarios.AnyAsync())
                {
                    db.Usuarios.AddRange(
                        new Usuario { Nome = "Administrador", Email = "admin@edoce.com", SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Perfil = Perfis.Admin },
                        new Usuario { Nome = "Maria Joaquina", Email = "cliente@edoce.com", SenhaHash = BCrypt.Net.BCrypt.HashPassword("Cliente@123"), Perfil = Perfis.Cliente });
                    await db.SaveChangesAsync();
                    log.LogInformation("Usuários iniciais criados (admin@edoce.com e cliente@edoce.com).");
                }
            }
            catch (Exception ex)
            {
                log.LogWarning(ex, "Seeder não executado. Aplique as migrations (Update-Database) e reinicie a API.");
            }
        }
    }
}
