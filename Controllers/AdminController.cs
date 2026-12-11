using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;

namespace MusicHub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(MusicHubContext context) : Controller
    {
        private readonly MusicHubContext _context = context;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Busca os usuários ativos para exibir no painel administrativo
            var usuarios = await _context.Usuario
                .Where(u => !u.Excluido)
                .OrderByDescending(u => u.DataCadastro)
                .ToListAsync();

            return View(usuarios);
        }
    }
}
