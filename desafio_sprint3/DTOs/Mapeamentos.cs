using desafio_sprint3.Models;

namespace desafio_sprint3.DTOs
{
    public static class Mapeamentos
    {
        public static CategoriaResponseDto ToResponse(this Categoria c) => new()
        {
            Id = c.Id,
            Nome = c.Nome
        };

        public static ProdutoResponseDto ToResponse(this Produto p) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Estoque = p.Estoque,
            Disponivel = p.Disponivel,
            CategoriaId = p.CategoriaId,
            CategoriaNome = p.Categoria?.Nome ?? string.Empty
        };

        public static PedidoResponseDto ToResponse(this Pedido p) => new()
        {
            Id = p.Id,
            Data = p.Data,
            Status = p.Status.ToString(),
            ValorTotal = p.ValorTotal,
            UsuarioId = p.UsuarioId,
            UsuarioNome = p.Usuario?.Nome ?? string.Empty,
            Itens = p.Itens.Select(i => new ItemPedidoResponseDto
            {
                ProdutoId = i.ProdutoId,
                ProdutoNome = i.Produto?.Nome ?? string.Empty,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }
}
