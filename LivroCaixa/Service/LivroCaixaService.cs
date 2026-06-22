using LivroCaixa.Data;
using LivroCaixa.Dto;
using LivroCaixa.Models;
using Microsoft.EntityFrameworkCore;

namespace LivroCaixa.Service
{
    public class LivroCaixaService : ILivroCaixaService
    {
        private readonly ApplicationDbContext _context;

        public LivroCaixaService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task SalvarLancamentoComNotas(Lancamento lancamento, List<IFormFile> arquivos)
        {
            // 1. Primeiro salvamos o lançamento para gerar o Id dele
            _context.Add(lancamento);
            await _context.SaveChangesAsync();

            // 2. Se houver arquivos, iteramos e salvamos cada um
            if (arquivos != null && arquivos.Any())
            {
                foreach (var arquivo in arquivos)
                {
                    if (arquivo.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            await arquivo.CopyToAsync(ms);

                            var novaNota = new NotaFiscal
                            {
                                NomeArquivo = arquivo.FileName,
                                Extensao = Path.GetExtension(arquivo.FileName),
                                Conteudo = ms.ToArray(),
                                LancamentoId = lancamento.Id // Vincula ao lançamento criado acima
                            };

                            _context.NotasFiscais.Add(novaNota);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> CalcularSaldoMes(int mes, int ano, string usuarioId)
        {
            var totalEntradas = await _context.Lancamentos
                .Where(l => l.UsuarioId == usuarioId && l.Data.Month == mes && l.Data.Year == ano && l.Tipo == TipoLancamento.Entrada)
                .SumAsync(l => l.Valor);

            var totalSaidas = await _context.Lancamentos
                .Where(l => l.UsuarioId == usuarioId && l.Data.Month == mes && l.Data.Year == ano && l.Tipo == TipoLancamento.Saida)
                .SumAsync(l => l.Valor);

            return totalEntradas - totalSaidas;
        }


        public async Task<List<Lancamento>> ListarLancamentosMes(int mes, int ano, string usuarioId)
        {
            return await _context.Lancamentos
                .AsNoTracking()
                .Include(l => l.Categoria) // Já estava aqui
                .Include(l => l.Anexos)    // <-- ADICIONE ESTA LINHA AQUI!
                .Where(l => l.UsuarioId == usuarioId
                            && l.Data.Month == mes
                            && l.Data.Year == ano)
                .OrderBy(l => l.Data)
                .ToListAsync();
        }



        public async Task CriarCategoriasPadrao(string usuarioId)
        {
            // Verifica se o usuário já possui categorias para não duplicar
            if (await _context.Categorias.AnyAsync(c => c.UserId == usuarioId))
                return;

            var categoriasPadrao = new List<CategoriaMEI>
    {
        // Entradas (Receitas)
        new CategoriaMEI { Nome = "Venda de Mercadorias (Comércio)", Tipo = TipoLancamento.Entrada, UserId = usuarioId },
        new CategoriaMEI { Nome = "Prestação de Serviços", Tipo = TipoLancamento.Entrada, UserId = usuarioId },
        new CategoriaMEI { Nome = "Industrialização", Tipo = TipoLancamento.Entrada, UserId = usuarioId },
        
        // Saídas (Despesas comuns)
        new CategoriaMEI { Nome = "Compra de Insumos/Mercadorias", Tipo = TipoLancamento.Saida, UserId = usuarioId },
        new CategoriaMEI { Nome = "Aluguel/Energia/Internet", Tipo = TipoLancamento.Saida, UserId = usuarioId },
        new CategoriaMEI { Nome = "Marketing e Softwares", Tipo = TipoLancamento.Saida, UserId = usuarioId }
    };

            _context.Categorias.AddRange(categoriasPadrao);
            await _context.SaveChangesAsync();
        }

        public async Task<DashboardDTO> ObterDadosDashboard(int mes, int ano, string usuarioId)
        {
            var lancamentos = await _context.Lancamentos
                .AsNoTracking()
                .Where(l => l.UsuarioId == usuarioId && l.Data.Month == mes && l.Data.Year == ano)
                .Include(l => l.Categoria)
                .ToListAsync();

            var dto = new DashboardDTO
            {
                TotalEntradas = lancamentos.Where(l => l.Tipo == TipoLancamento.Entrada).Sum(l => l.Valor),
                TotalSaidas = lancamentos.Where(l => l.Tipo == TipoLancamento.Saida).Sum(l => l.Valor),

                // Agrupamento por categoria para o gráfico de rosca
                ResumoCategorias = lancamentos
                    .GroupBy(l => l.Categoria.Nome)
                    .Select(g => new CategoriaResumoDTO
                    {
                        Nome = g.Key,
                        Valor = g.Sum(x => x.Valor)
                    }).ToList()
            };

            return dto;
        }

        // Busca o lançamento para carregar na tela de edição
        public async Task<Lancamento> ObterPorId(int id, string usuarioId)
        {
            return await _context.Lancamentos
                .Include(l => l.Anexos)
                .FirstOrDefaultAsync(l => l.Id == id && l.UsuarioId == usuarioId);
        }

        // Atualiza o lançamento e adiciona novos anexos se houver
        public async Task AtualizarLancamento(Lancamento lancamentoEditado, List<IFormFile> arquivos, string usuarioId)
        {
            var lancamentoNoBanco = await _context.Lancamentos
                .Include(l => l.Anexos)
                .FirstOrDefaultAsync(l => l.Id == lancamentoEditado.Id && l.UsuarioId == usuarioId);

            if (lancamentoNoBanco == null) return;

            // 1. Atualização Manual para garantir o Tracking
            lancamentoNoBanco.Descricao = lancamentoEditado.Descricao;
            lancamentoNoBanco.Valor = lancamentoEditado.Valor;
            lancamentoNoBanco.Data = lancamentoEditado.Data;
            lancamentoNoBanco.CategoriaId = lancamentoEditado.CategoriaId;
            lancamentoNoBanco.Tipo = lancamentoEditado.Tipo;

            // 2. Processa os novos arquivos
            if (arquivos != null && arquivos.Any())
            {
                foreach (var arquivo in arquivos)
                {
                    using var ms = new MemoryStream();
                    await arquivo.CopyToAsync(ms);

                    var novaNota = new NotaFiscal
                    {
                        NomeArquivo = arquivo.FileName,
                        Conteudo = ms.ToArray(),
                        Extensao = Path.GetExtension(arquivo.FileName).ToLower(),
                        DataUpload = DateTime.Now,
                        LancamentoId = lancamentoNoBanco.Id
                    };

                    // Forçamos o Entity Framework a entender que é uma nova entidade
                    _context.NotasFiscais.Add(novaNota);
                }
            }

            // 3. Forçar o estado de Modificado antes de salvar
            _context.Entry(lancamentoNoBanco).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        // Exclui o lançamento e o EF se encarrega dos anexos (se configurado Cascade)
        public async Task ExcluirLancamento(int id, string usuarioId)
        {
            var lancamento = await _context.Lancamentos
                .FirstOrDefaultAsync(l => l.Id == id && l.UsuarioId == usuarioId);

            if (lancamento != null)
            {
                _context.Lancamentos.Remove(lancamento);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ExcluirAnexo(int anexoId, string usuarioId)
        {
            // Buscamos o anexo garantindo que o Lancamento pai pertence ao usuário
            var anexo = await _context.NotasFiscais
                .Include(n => n.Lancamento)
                .FirstOrDefaultAsync(n => n.Id == anexoId && n.Lancamento.UsuarioId == usuarioId);

            if (anexo != null)
            {
                _context.NotasFiscais.Remove(anexo);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AtualizarDadosAnexo(int anexoId, IFormFile novoArquivo, string usuarioId)
        {
            var anexoExistente = await _context.NotasFiscais
                .Include(n => n.Lancamento)
                .FirstOrDefaultAsync(n => n.Id == anexoId && n.Lancamento.UsuarioId == usuarioId);

            if (anexoExistente != null && novoArquivo != null)
            {
                using var ms = new MemoryStream();
                await novoArquivo.CopyToAsync(ms);

                anexoExistente.NomeArquivo = novoArquivo.FileName;
                anexoExistente.Extensao = Path.GetExtension(novoArquivo.FileName);
                anexoExistente.Conteudo = ms.ToArray();

                _context.NotasFiscais.Update(anexoExistente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
