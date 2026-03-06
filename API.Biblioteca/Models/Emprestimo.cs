namespace API.Biblioteca.Models
{
    public class Emprestimo
    {
        public Guid EmprestimoId { get; set; }

        // Campo Data e Hora do emprestimo, com valor padrão definido para a data e hora atual
        public DateTime? DataEmprestimo { get; set; }
        public DateTime? DataDevolucao { get; set; } = DateTime.Now.AddDays(10);
        public bool Devolvido { get; set; } = false; // Campo para indicar se o livro foi devolvido, com valor padrão definido como false
        public Guid ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

    }
}
