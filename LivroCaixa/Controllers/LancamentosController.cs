using LivroCaixa.Data;
using LivroCaixa.Models;
using LivroCaixa.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LivroCaixa.Controllers
{
    [Authorize]
    public class LancamentoController : Controller
    {
        private readonly ILivroCaixaService _service;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public LancamentoController(ILivroCaixaService service, UserManager<IdentityUser> userManager, ApplicationDbContext context)
        {
            _service = service;
            _userManager = userManager;
            _context = context;
        }

        // Exibe a listagem de lançamentos do mês atual
        public async Task<IActionResult> Index(int? mes, int? ano)
        {
            var m = mes ?? DateTime.Now.Month;
            var a = ano ?? DateTime.Now.Year;
            var userId = _userManager.GetUserId(User);

            // O Service agora deve incluir os .Anexos
            var lancamentos = await _service.ListarLancamentosMes(m, a, userId);

            ViewBag.TotalReceitas = lancamentos
                .Where(l => l.Tipo == TipoLancamento.Entrada)
                .Sum(l => l.Valor);

            ViewBag.TotalDespesas = lancamentos
                .Where(l => l.Tipo == TipoLancamento.Saida)
                .Sum(l => l.Valor);

            ViewBag.Mes = m;
            ViewBag.Ano = a;

            return View(lancamentos);
        }

        

        // Abre a tela de novo lançamento
        // GET: Lancamentos/Create
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);

            // BUSCA AS CATEGORIAS: Precisamos carregar o que foi criado no registro
            var categorias = await _context.Categorias
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            // ALIMENTA A VIEW: Sem isso, o <select> fica vazio
            ViewBag.CategoriaId = new SelectList(categorias, "Id", "Nome");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Lancamento lancamento, List<IFormFile> arquivosNotas)
        {
            var userId = _userManager.GetUserId(User);
            lancamento.UsuarioId = userId; // Verifique se na Model é UsuarioId ou UserId

            // CORREÇÃO: Remova as propriedades que o validador tenta preencher sozinho
            ModelState.Remove("Categoria");
            ModelState.Remove("Anexos");
            ModelState.Remove("UsuarioId");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                await _service.SalvarLancamentoComNotas(lancamento, arquivosNotas);
                return RedirectToAction(nameof(Index));
            }

            // Se falhar, repopula o select
            var categorias = await _context.Categorias
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            ViewBag.CategoriaId = new SelectList(categorias, "Id", "Nome", lancamento.CategoriaId);
            return View(lancamento);
        }


        public async Task<IActionResult> BaixarNota(int id)
        {
            var nota = await _context.NotasFiscais.FindAsync(id);
            if (nota == null) return NotFound();

            // O MIME Type pode ser genérico ou baseado na extensão
            return File(nota.Conteudo, "application/octet-stream", nota.NomeArquivo);
        }


        // GET: Lancamento/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var lancamento = await _service.ObterPorId(id, usuarioId); // Deve incluir .Include(l => l.Anexos)

            if (lancamento == null) return NotFound();

            // Preenche o SelectList das categorias
            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome", lancamento.CategoriaId);

            return View(lancamento);
        }

        // POST: Lancamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Lancamento lancamento, List<IFormFile> novosAnexos)
        {
            if (id != lancamento.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    // Chame o serviço passando o objeto completo e os novos arquivos
                    await _service.AtualizarLancamento(lancamento, novosAnexos, usuarioId);

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Erro ao atualizar: " + ex.Message);
                }
            }
            // Se chegar aqui, algo falhou, recarregue as categorias para a View
            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome", lancamento.CategoriaId);
            return View(lancamento);
        }

        // POST: Lancamento/Delete/5
        [HttpPost]
        [Route("Lancamento/DeleteConfirmed/{id}")] // Alinhado com o nome da Action e o JS
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

            await _service.ExcluirLancamento(id, usuarioId);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> ExcluirAnexo(int id)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                await _service.ExcluirAnexo(id, usuarioId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Relatorios(int? mes, int? ano)
        {
            // Define o mês e ano atual como padrão, caso não venham no filtro
            int mesConsulta = mes ?? DateTime.Now.Month;
            int anoConsulta = ano ?? DateTime.Now.Year;

            // Busca os lançamentos do período (ajuste os nomes conforme seu banco de dados)
            var lancamentos = await _context.Lancamentos
                .Include(l => l.Categoria)
                .Where(l => l.Data.Month == mesConsulta && l.Data.Year == anoConsulta)
                .ToListAsync();

            // Monta o DTO para a View
            var dashboardDto = new LivroCaixa.Dto.DashboardDTO
            {
                TotalEntradas = lancamentos.Where(l => l.Tipo == TipoLancamento.Entrada).Sum(l => l.Valor),
                TotalSaidas = lancamentos.Where(l => l.Tipo == TipoLancamento.Saida).Sum(l => l.Valor),
                ResumoCategorias = lancamentos
                    .Where(l => l.Tipo == TipoLancamento.Saida)
                    .GroupBy(l => l.Categoria?.Nome ?? "Geral")
                    .Select(g => new LivroCaixa.Dto.CategoriaResumoDTO
                    {
                        Nome = g.Key,
                        Valor = g.Sum(l => l.Valor)
                    }).ToList()
            };

            // Passamos o mês e ano via ViewBag para manter os campos do filtro preenchidos na View
            ViewBag.Mes = mesConsulta;
            ViewBag.Ano = anoConsulta;

            return View(dashboardDto);
        }
    }
}
