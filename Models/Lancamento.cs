
using System.ComponentModel.DataAnnotations;

namespace NixCore.Models
{
    public class Lancamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a descrição.")]
        [StringLength(100)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999999)]
        public decimal Valor { get; set; }

        [Required]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        public DateTime Data { get; set; }

        [Required]
        public int CategoriaId { get; set; }

        // Relacionamento com Categoria
        public Categoria? Categoria { get; set; }
    }
}