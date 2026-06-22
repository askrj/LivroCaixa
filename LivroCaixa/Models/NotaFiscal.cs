using System.ComponentModel.DataAnnotations;

namespace LivroCaixa.Models
{
    public class NotaFiscal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string NomeArquivo { get; set; }

        [Required]
        public string Extensao { get; set; } // .pdf, .jpg, .png

        [Required]
        public byte[] Conteudo { get; set; } // O arquivo em si (BLOB)

        public DateTime DataUpload { get; set; } = DateTime.Now;

        // Relacionamento 1:N
        public int LancamentoId { get; set; }
        public virtual Lancamento Lancamento { get; set; }
    }
}
