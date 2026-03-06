using System.ComponentModel.DataAnnotations;

namespace API.Biblioteca.Models
{
    public class Livro
    {
        public Guid LivroId { get; set; }
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public int AnoPublicacao { get; set; }
        [Required]
        public string? ISBN { get; set; }
 
        public string? UrlCapa { get; set; }
        [Required]
        public string? Editora { get; set; }
        [Required]
        public string? Edicao { get; set; }

        // Propriedade de navegação para a relação N:M com Genero
        public ICollection<Genero>? Generos { get; set; }
    }
}
