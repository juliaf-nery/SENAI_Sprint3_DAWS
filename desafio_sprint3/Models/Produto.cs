namespace desafio_sprint3.Models
{
    /// Item do cardápio
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public int Estoque { get; set; }

        // Permite tirar o item do cardápio sem apagá-lo
        public bool Disponivel { get; set; } = true;

        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}
