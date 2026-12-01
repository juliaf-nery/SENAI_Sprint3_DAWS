namespace desafio_sprint3.Models
{
    // Agrupa os produtos do cardápio
    public class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        // Relacionamento 1:N
        public List<Produto> Produtos { get; set; } = new();
    }
}
