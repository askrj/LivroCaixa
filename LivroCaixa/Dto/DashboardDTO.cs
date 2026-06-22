namespace LivroCaixa.Dto
{
    public class DashboardDTO
    {
        public decimal TotalEntradas { get; set; }
        public decimal TotalSaidas { get; set; }
        public decimal SaldoFinal => TotalEntradas - TotalSaidas;

        // Dados para o gráfico de pizza/rosca (Gastos por Categoria)
        public List<CategoriaResumoDTO> ResumoCategorias { get; set; } = new();

        public List<string> Labels => ResumoCategorias.Select(c => c.Nome).ToList();
        public List<decimal> Valores => ResumoCategorias.Select(c => c.Valor).ToList();

        // Dados para o gráfico de barras (Evolução mensal)
        public List<decimal> EvolucaoMensalEntradas { get; set; } = new();
    }

    public class CategoriaResumoDTO
    {
        public string Nome { get; set; }
        public decimal Valor { get; set; }
    }
}
