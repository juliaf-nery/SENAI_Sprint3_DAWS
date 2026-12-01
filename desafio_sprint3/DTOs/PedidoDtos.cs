using System.ComponentModel.DataAnnotations;
using desafio_sprint3.Models;

namespace desafio_sprint3.DTOs
{
    // Item enviado pelo cliente: apenas o Id do produto e a quantidade
    public class ItemPedidoCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Informe um produto válido.")]
        public int ProdutoId { get; set; }

        [Range(1, 1000, ErrorMessage = "A quantidade de cada item deve estar entre 1 e 1000.")]
        public int Quantidade { get; set; }
    }


    // Pedido enviado pelo cliente. Não existe preço, total, data, status nem usuário
    public class PedidoCreateDto
    {
        [Required(ErrorMessage = "Informe os itens do pedido.")]
        [MinLength(1, ErrorMessage = "O pedido deve ter pelo menos um item.")]
        public List<ItemPedidoCreateDto> Itens { get; set; } = new();
    }

    public class StatusPedidoDto
    {
        [Required(ErrorMessage = "Informe o novo status (Aberto, Pago, Entregue ou Cancelado).")]
        [EnumDataType(typeof(StatusPedido), ErrorMessage = "Status inválido.")]
        public StatusPedido? Status { get; set; }
    }

    public class ItemPedidoResponseDto
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PedidoResponseDto
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNome { get; set; } = string.Empty;
        public List<ItemPedidoResponseDto> Itens { get; set; } = new();
    }
}
