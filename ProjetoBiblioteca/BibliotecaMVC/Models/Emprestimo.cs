using System.ComponentModel.DataAnnotations;

namespace BibliotecaMVC.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        [Display(Name = "Usuário")]
        public int UsuarioId { get; set; }

        [Display(Name = "Livro")]
        public int LivroId { get; set; }

        [Display(Name = "Data do Empréstimo")]
        public DateTime DataEmprestimo { get; set; }

        [Display(Name = "Data Prevista")]
        public DateTime DataPrevistaDevolucao { get; set; }

        [Display(Name = "Data da Devolução")]
        public DateTime? DataRealDevolucao { get; set; }

        public decimal Multa { get; set; } = 0;

        public string Status { get; set; } = "Emprestado";

        public Usuario? Usuario { get; set; }

        public Livro? Livro { get; set; }
    }
}