
using System.ComponentModel.DataAnnotations;

namespace NixCore.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da categoria.")]
        [StringLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Tipo { get; set; } = string.Empty;

        // Uma categoria pode possuir vários lançamentos
        public ICollection<Lancamento> Lancamentos { get; set; }
            = new List<Lancamento>();
    }
}