using LivroCaixa.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LivroCaixa.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ILivroCaixaService _service;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ILivroCaixaService service, UserManager<IdentityUser> userManager)
        {
            _service = service;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(int? mes, int? ano)
        {
            var m = mes ?? DateTime.Now.Month;
            var a = ano ?? DateTime.Now.Year;
            var userId = _userManager.GetUserId(User);

            var dados = await _service.ObterDadosDashboard(m, a, userId);
            return View(dados);
        }
    }
}
