using desafio_sprint3.DTOs;
using desafio_sprint3.Exceptions;
using desafio_sprint3.Models;
using desafio_sprint3.Repositories;

namespace desafio_sprint3.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categorias;

        public CategoriaService(ICategoriaRepository categorias)
        {
            _categorias = categorias;
        }

        public async Task<IEnumerable<CategoriaResponseDto>> ListarAsync()
        {
            var lista = await _categorias.ListarAsync();
            return lista.Select(c => c.ToResponse());
        }

        public async Task<CategoriaResponseDto> ObterPorIdAsync(int id)
        {
            var categoria = await _categorias.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Categoria não encontrada.");
            return categoria.ToResponse();
        }

        public async Task<CategoriaResponseDto> CriarAsync(CategoriaCreateDto dto)
        {
            var nome = dto.Nome.Trim();

            if (await _categorias.NomeExisteAsync(nome))
                throw new ConflictException("Já existe uma categoria com esse nome.");

            var categoria = new Categoria { Nome = nome };
            await _categorias.AdicionarAsync(categoria);
            return categoria.ToResponse();
        }

        public async Task<CategoriaResponseDto> AtualizarAsync(int id, CategoriaUpdateDto dto)
        {
            var categoria = await _categorias.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Categoria não encontrada.");

            var nome = dto.Nome.Trim();

            if (await _categorias.NomeExisteAsync(nome, id))
                throw new ConflictException("Já existe uma categoria com esse nome.");

            categoria.Nome = nome;
            await _categorias.SalvarAsync();
            return categoria.ToResponse();
        }

        public async Task ExcluirAsync(int id)
        {
            var categoria = await _categorias.ObterPorIdAsync(id)
                ?? throw new NotFoundException("Categoria não encontrada.");

            if (await _categorias.PossuiProdutosAsync(id))
                throw new ConflictException("Não é possível excluir uma categoria que possui produtos.");

            await _categorias.RemoverAsync(categoria);
        }
    }
}
