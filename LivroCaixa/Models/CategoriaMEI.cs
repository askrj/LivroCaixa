using System.ComponentModel.DataAnnotations;

namespace LivroCaixa.Models
{
    public class CategoriaMEI
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [StringLength(50)]
        public string Nome { get; set; }

        public bool Ativo { get; set; } = true;

        public TipoLancamento Tipo { get; set; }

        // Altere de UsuarioId para UserId
        public string UserId { get; set; }
    }
}
