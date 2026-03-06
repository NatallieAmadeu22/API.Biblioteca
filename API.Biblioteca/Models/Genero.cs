using System.ComponentModel.DataAnnotations;

namespace API.Biblioteca.Models
{
    public class Genero
    {
        public int GeneroId { get; set; }
        [Required]
        public string Nome { get; set; }

        // Propriedade de navegação para a relação N:M com Genero
        public ICollection<Livro>? Livros { get; set; }
    }
}
