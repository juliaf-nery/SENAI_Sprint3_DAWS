using System.ComponentModel.DataAnnotations.Schema;

namespace desafio_sprint3.Models
{
    public class ItemPedido
    {
        public int Id { get; set; }

        public int Quantidade { get; set; }

        // Preço do produto NO MOMENTO da compra (preserva o histórico se o preço mudar depois)
        public decimal PrecoUnitario { get; set; }

        public int PedidoId { get; set; }

        public Pedido? Pedido { get; set; }

        public int ProdutoId { get; set; }

        public Produto? Produto { get; set; }

        [NotMapped]
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
