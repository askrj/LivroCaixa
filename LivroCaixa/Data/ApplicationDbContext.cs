using LivroCaixa.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LivroCaixa.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        private readonly string? _userId;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lancamento> Lancamentos { get; set; }
        public DbSet<NotaFiscal> NotasFiscais { get; set; }
        public DbSet<CategoriaMEI> Categorias { get; set; } // Nova tabela!

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configurações adicionais se necessário
            builder.Entity<Lancamento>()
                .Property(l => l.Descricao)
                .IsRequired();

            // Configuração da relação 1:N entre Lancamento e NotaFiscal
            builder.Entity<NotaFiscal>()
                .HasOne(n => n.Lancamento)      // Uma NotaFiscal possui um Lancamento
                .WithMany(l => l.Anexos)        // Um Lancamento possui muitos Anexos (NotasFiscais)
                .HasForeignKey(n => n.LancamentoId) // Chave estrangeira na tabela NotaFiscal
                .OnDelete(DeleteBehavior.Cascade); // Se deletar o lançamento, deleta os anexos

            // Filtro Global de Segurança (que configuramos anteriormente)
            if (!string.IsNullOrEmpty(_userId))
            {
                builder.Entity<Lancamento>().HasQueryFilter(l => l.UsuarioId == _userId);
            }
        
        }

        
    }
}
