using System.ComponentModel.DataAnnotations;

namespace API.Biblioteca.Models
{
    public class Genero
    {
        // Id da classe dever ser o nome da classe + "Id"
        public Guid GeneroId { get; set; }
        [Required]
        public string? Nome { get; set; }

        // Propriedade de navegação para a relação muitos-para-muitos com Genero
        public ICollection<Livro>? Livros { get; set; }

    }
}
