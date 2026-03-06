using System.ComponentModel.DataAnnotations;

namespace API.Biblioteca.Models
{
    public class Cliente
    {
        public Guid ClienteId { get; set; }
        [Required]
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public DateOnly DataDeNascimento { get; set; }

    }
}
