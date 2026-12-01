namespace desafio_sprint3.Models
{
    public enum StatusPedido
    {
        Aberto,
        Pago,
        Entregue,
        Cancelado
    }

    public class Pedido
    {
        public int Id { get; set; }

        // Definida pelo servidor no momento da criação
        public DateTime Data { get; set; }

        public StatusPedido Status { get; set; } = StatusPedido.Aberto;

        // Calculado pelo servidor (soma dos subtotais dos itens)
        public decimal ValorTotal { get; set; }

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public List<ItemPedido> Itens { get; set; } = new();
    }
}
