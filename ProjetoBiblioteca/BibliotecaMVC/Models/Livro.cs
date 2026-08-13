using System.ComponentModel.DataAnnotations;

namespace BibliotecaMVC.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome obrigatório")]
        [Display(Name = "Nome do Livro")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Autor obrigatório")]
        public string Autor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantidade obrigatória")]
        [Display(Name = "Quantidade em Estoque")]
        [Range(0, 9999)]
        public int QuantidadeEstoque { get; set; }

        [Required(ErrorMessage = "Faixa etária obrigatória")]
        [Display(Name = "Faixa Etária")]
        public int FaixaEtaria { get; set; }

        [Required(ErrorMessage = "Categoria obrigatória")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ano obrigatório")]
        [Display(Name = "Ano de Publicação")]
        public int AnoPublicacao { get; set; }
    }
}