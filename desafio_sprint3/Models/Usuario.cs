namespace desafio_sprint3.Models
{
    /// Perfis de acesso aceitos pela API
    public static class Perfis
    {
        // Perfil de administrador: pode criar/editar/excluir produtos e categorias
        public const string Admin = "Admin";

        // Perfil de cliente: pode fazer pedidos
        public const string Cliente = "Cliente";
    }

    public class Usuario
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Nunca guarda a senha pura somente o hash
        public string SenhaHash { get; set; } = string.Empty;

        public string Perfil { get; set; } = Perfis.Cliente;

        public List<Pedido> Pedidos { get; set; } = new();
    }
}
