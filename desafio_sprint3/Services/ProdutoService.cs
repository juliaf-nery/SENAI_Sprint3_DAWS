using desafio_sprint3.DTOs;
using desafio_sprint3.Exceptions;
using desafio_sprint3.Models;
using desafio_sprint3.Repositories;

namespace desafio_sprint3.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtos;
        private readonly ICategoriaRepository _categorias;

        public ProdutoService(IProdutoRepository produtos, ICategoriaRepository categorias)
        {
            _produtos = produtos;
            _categorias = categorias;
        }

        // Apenas o Admin pode ver os produtos indisponíveis
        public async Task<IEnumerable<ProdutoResponseDto>> ListarAsync(int? categoriaId, bool incluirIndisponiveis)
        {
            var lista = await _produtos.ListarAsync(categoriaId, somenteDisponiveis: !incluirIndisponiveis);
            return lista.Select(p => p.ToResponse());
        }

        public async Task<ProdutoResponseDto> ObterPorIdAsync(int id, bool incluirIndisponiveis)
        {
            var produto = await _produtos.ObterPorIdAsync(id);

            if (produto == null || (!incluirIndisponiveis && !produto.Disponivel))
                throw new NotFoundException("Produto não encontrado.");

            return produto.ToResponse();
        }

        public async Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto)
        {
            ValidarRegras(dto.Preco, dto.Estoque);
            var categoria = await ObterCategoriaValidaAsync(dto.CategoriaId);

            var produto = new Produto
            {
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao.Trim(),
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                Disponivel = dto.Disponivel,
                CategoriaId = categoria.Id,
                Categoria = categoria
            };

            await _produtos.AdicionarAsync(produto);
            return produto.ToResponse();
        }

        public async Task<ProdutoResponseDto> AtualizarAsync(int id, ProdutoUpdateDto dto)
        {
            var produto = await _produtos.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Produto não encontrado.");

            ValidarRegras(dto.Preco, dto.Estoque);
            var categoria = await ObterCategoriaValidaAsync(dto.CategoriaId);

            produto.Nome = dto.Nome.Trim();
            produto.Descricao = dto.Descricao.Trim();
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;
            produto.Disponivel = dto.Disponivel;
            produto.CategoriaId = categoria.Id;
            produto.Categoria = categoria;

            await _produtos.SalvarAsync();
            return produto.ToResponse();
        }

        public async Task ExcluirAsync(int id)
        {
            var produto = await _produtos.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Produto não encontrado.");

            if (await _produtos.PossuiPedidosAsync(id))
                throw new ConflictException("Este produto já foi vendido e não pode ser excluído. Marque-o como indisponível.");

            await _produtos.RemoverAsync(produto);
        }

        private static void ValidarRegras(decimal preco, int estoque)
        {
            if (preco <= 0)
                throw new BusinessException("O preço deve ser maior que zero.");
            if (estoque < 0)
                throw new BusinessException("O estoque não pode ser negativo.");
        }

        private async Task<Categoria> ObterCategoriaValidaAsync(int categoriaId)
        {
            return await _categorias.ObterPorIdAsync(categoriaId)
                ?? throw new BusinessException("A categoria informada não existe.");
        }
    }
}
