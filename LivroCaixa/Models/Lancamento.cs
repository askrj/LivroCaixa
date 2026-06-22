using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LivroCaixa.Models
{
    public class Lancamento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [StringLength(200)]
        public string Descricao { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valor { get; set; }

        [Required]
        public TipoLancamento Tipo { get; set; }

        // FK para a nova tabela de Categoria
        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        [ValidateNever]
        public virtual CategoriaMEI Categoria { get; set; }

        [Required]
        [ValidateNever]
        public string UsuarioId { get; set; }

        
        // Relacionamento 1:N - Um lançamento pode ter vários anexos
        [ValidateNever]
        public virtual ICollection<NotaFiscal> Anexos { get; set; } = new List<NotaFiscal>();
    }

    public enum TipoLancamento { Entrada = 1, Saida = 2 }
}

