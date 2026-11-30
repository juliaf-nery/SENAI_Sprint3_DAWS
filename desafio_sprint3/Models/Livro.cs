// Biblioteca para restrições de integridade dos atributos da tabela
using System.ComponentModel.DataAnnotations;

namespace desafio_sprint3.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Autor { get; set; } = string.Empty;

        public int AnoPublicacao { get; set; }
    }
}
