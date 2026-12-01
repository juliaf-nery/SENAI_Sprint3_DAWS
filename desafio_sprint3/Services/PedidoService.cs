using desafio_sprint3.DTOs;
using desafio_sprint3.Exceptions;
using desafio_sprint3.Models;
using desafio_sprint3.Repositories;

namespace desafio_sprint3.Services
{
    // Regras do pedido: o cliente envia só ProdutoId e Quantidade;

    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidos;
        private readonly IProdutoRepository _produtos;

        public PedidoService(IPedidoRepository pedidos, IProdutoRepository produtos)
        {
            _pedidos = pedidos;
            _produtos = produtos;
        }

        public async Task<PedidoResponseDto> CriarAsync(int usuarioId, PedidoCreateDto dto)
        {
            if (dto.Itens == null || dto.Itens.Count == 0)
                throw new BusinessException("O pedido deve ter pelo menos um item.");

            // Ao identificar que já tem o produto na lista, ele é somado ao estoque atual
            var itens = dto.Itens
                .GroupBy(i => i.ProdutoId)
                .Select(g => new { ProdutoId = g.Key, Quantidade = g.Sum(i => i.Quantidade) })
                .ToList();

            if (itens.Any(i => i.Quantidade <= 0))
                throw new BusinessException("A quantidade de cada item deve ser maior que zero.");

            var ids = itens.Select(i => i.ProdutoId).ToList();
            var produtos = await _produtos.ObterPorIdsAsync(ids);

            var inexistentes = ids.Except(produtos.Select(p => p.Id)).ToList();
            if (inexistentes.Count > 0)
                throw new NotFoundException($"Produto(s) não encontrado(s): {string.Join(", ", inexistentes)}.");

            // 1ª passada: valida tudo ANTES de alterar qualquer estoque
            foreach (var item in itens)
            {
                var produto = produtos.First(p => p.Id == item.ProdutoId);

                if (!produto.Disponivel)
                    throw new BusinessException($"O produto \"{produto.Nome}\" não está disponível.");

                if (produto.Estoque < item.Quantidade)
                    throw new BusinessException(
                        $"Estoque insuficiente para \"{produto.Nome}\". Disponível: {produto.Estoque}.");
            }

            // Monta o pedido copiando o preço atual e dando baixa no estoque
            var pedido = new Pedido
            {
                Data = DateTime.Now,
                Status = StatusPedido.Aberto,
                UsuarioId = usuarioId
            };

            foreach (var item in itens)
            {
                var produto = produtos.First(p => p.Id == item.ProdutoId);
                produto.Estoque -= item.Quantidade;

                pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco   // histórico do preço do momento da compra
                });
            }

            pedido.ValorTotal = pedido.Itens.Sum(i => i.Subtotal);

            await _pedidos.AdicionarAsync(pedido);   // pedido + itens + estoque em uma transação

            var salvo = await _pedidos.ObterPorIdAsync(pedido.Id)
                ?? throw new NotFoundException("Pedido não encontrado.");
            return salvo.ToResponse();
        }

        public async Task<IEnumerable<PedidoResponseDto>> ListarTodosAsync()
        {
            var lista = await _pedidos.ListarAsync(null);
            return lista.Select(p => p.ToResponse());
        }

        public async Task<IEnumerable<PedidoResponseDto>> ListarDoUsuarioAsync(int usuarioId)
        {
            var lista = await _pedidos.ListarAsync(usuarioId);
            return lista.Select(p => p.ToResponse());
        }

        public async Task<PedidoResponseDto> ObterPorIdAsync(int id, int usuarioId, bool ehAdmin)
        {
            var pedido = await _pedidos.ObterPorIdAsync(id);

            if (pedido == null || (!ehAdmin && pedido.UsuarioId != usuarioId))
                throw new NotFoundException("Pedido não encontrado.");

            return pedido.ToResponse();
        }

        public async Task<PedidoResponseDto> AtualizarStatusAsync(int id, StatusPedido novoStatus)
        {
            var pedido = await _pedidos.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Pedido não encontrado.");

            if (pedido.Status == StatusPedido.Entregue || pedido.Status == StatusPedido.Cancelado)
                throw new BusinessException($"O pedido já está {pedido.Status} e não pode mais ser alterado.");

            if (novoStatus == pedido.Status)
                throw new BusinessException($"O pedido já está com o status {novoStatus}.");

            if (novoStatus == StatusPedido.Aberto)
                throw new BusinessException("Não é possível voltar um pedido para Aberto.");

            // Cancelar devolve os itens ao estoque
            if (novoStatus == StatusPedido.Cancelado)
            {
                foreach (var item in pedido.Itens)
                {
                    if (item.Produto != null)
                        item.Produto.Estoque += item.Quantidade;
                }
            }

            pedido.Status = novoStatus;
            await _pedidos.SalvarAsync();
            return pedido.ToResponse();
        }
    }
}
