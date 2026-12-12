using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.ViewModels;

namespace MusicHub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(MusicHubContext context) : Controller
    {
        private readonly MusicHubContext _context = context;

        private int UsuarioLogadoId()
        {
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
            return id;
        }

        // Painel: números gerais, cada um levando para a sua tela de gestão
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(new PainelAdminViewModel
            {
                Musicas = await _context.Musica.CountAsync(m => !m.Excluido),
                Albuns = await _context.Album.CountAsync(a => !a.Excluido),
                Artistas = await _context.Artista.CountAsync(a => !a.Excluido),
                Usuarios = await _context.Usuario.CountAsync(u => !u.Excluido)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Usuarios(string? busca)
        {
            var consulta = _context.Usuario.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca));

            ViewBag.Busca = busca;
            ViewBag.MeuId = UsuarioLogadoId();

            return View(await consulta
                .OrderBy(u => u.Excluido)
                .ThenByDescending(u => u.DataCadastro)
                .ToListAsync());
        }

        // exclusão lógica: a conta não consegue mais entrar, mas o histórico é mantido
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Excluir(int id) => MarcarExcluidoAsync(id, true);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Reativar(int id) => MarcarExcluidoAsync(id, false);

        private async Task<IActionResult> MarcarExcluidoAsync(int id, bool excluido)
        {
            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);
            if (usuario is null) return NotFound();

            if (usuario.IdUsuario == UsuarioLogadoId())
            {
                TempData["Erro"] = "Você não pode excluir a própria conta.";
            }
            else
            {
                usuario.Excluido = excluido;
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = excluido ? "Usuário excluído." : "Usuário reativado.";
            }

            return RedirectToAction(nameof(Usuarios));
        }
    }
}
