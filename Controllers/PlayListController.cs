using MusicHub_MVC.Data;
using MusicHub_MVC.Models;

namespace MusicHub_MVC.Controllers;

[Authorize(Roles = "Administrador", "Ouvinte")]

public class PlaylistController : Controllers
{
    private readonly AppDbContext _context;

    public PlaylistController(MusicHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Musica> musicas = await _context.Musica
        .Include(m => m.IdMusicaNavigation)
        .OrderBy(m => m.Titulo)
        .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> CriarPlaylist(CriarPlayViewModel model)
    {
        if(!ModelState.Value)
        {
            return View(Playlist);
        }
         return RedirectionToAction(Playlist);
    }
}