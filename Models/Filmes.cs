using System.ComponentModel.DataAnnotations;

namespace FILMES_MVC.Models
{
    public class Filmes
    {
        public int Id { get; set; }

        [Required]
        public string? Titulo { get; set; }

        public string? Sinopse { get; set; }

        public decimal Nota { get; set; }

        public DateTime DataLancamento { get; set; }

        public string? Comentario { get; set; }
    }
}