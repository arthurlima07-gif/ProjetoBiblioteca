using System.ComponentModel.DataAnnotations;

namespace BibliotecaMVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome obrigatório")]
        [Display(Name = "Nome Completo")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de nascimento obrigatória")]
        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "E-mail obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter pelo menos 6 caracteres")]
        public string Senha { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;

        // NOVO CAMPO
        public bool EhAdministrador { get; set; } = false;

        public int Idade
        {
            get
            {
                var idade = DateTime.Today.Year - DataNascimento.Year;

                if (DataNascimento.Date > DateTime.Today.AddYears(-idade))
                    idade--;

                return idade;
            }
        }
    }
}