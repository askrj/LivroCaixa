using LivroCaixa.Dto;
using LivroCaixa.Models;

namespace LivroCaixa.Service
{
    public interface ILivroCaixaService
    {
        Task<List<Lancamento>> ListarLancamentosMes(int mes, int ano, string usuarioId);
        Task SalvarLancamentoComNotas(Lancamento lancamento, List<IFormFile> arquivosNotas);
        Task<decimal> CalcularSaldoMes(int mes, int ano, string usuarioId);
        Task CriarCategoriasPadrao(string usuarioId);
        Task<DashboardDTO> ObterDadosDashboard(int mes, int ano, string usuarioId);

        // --- NOVOS MÉTODOS PARA EDIÇÃO E EXCLUSÃO ---

        /// <summary>
        /// Busca um lançamento específico incluindo seus anexos
        /// </summary>
        Task<Lancamento> ObterPorId(int id, string usuarioId);

        /// <summary>
        /// Atualiza os dados do lançamento e processa novos arquivos anexados
        /// </summary>
        Task AtualizarLancamento(Lancamento lancamento, List<IFormFile> novosAnexos, string usuarioId);

        /// <summary>
        /// Remove o lançamento e todos os anexos vinculados a ele
        /// </summary>
        Task ExcluirLancamento(int id, string usuarioId);

        /// <summary>
        /// Remove um anexo específico (útil para a tela de edição)
        /// </summary>
        Task ExcluirAnexo(int anexoId, string usuarioId);
    }
}
