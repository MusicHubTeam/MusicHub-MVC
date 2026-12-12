using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// Busca da barra do header: /Busca?q=texto
[Authorize]
public class BuscaController : Controller
{
    private const int LimitePorTipo = 20;
    private readonly MusicHubContext _context;

    public BuscaController(MusicHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        var termo = (q ?? string.Empty).Trim();
        var vm = new BuscaViewModel { Termo = termo };

        if (termo.Length == 0) return View(vm);

        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        // ToLower: ignora maiúsculas e minúsculas
        var busca = termo.ToLower();

        vm.Musicas = await _context.Musica
            .Where(m => !m.Excluido && m.Titulo.ToLower().Contains(busca))
            .OrderBy(m => m.Titulo)
            .Select(m => new CardViewModel { Id = m.IdMusica, Titulo = m.Titulo, CapaUrl = m.CapaUrl })
            .Take(LimitePorTipo)
            .ToListAsync();

        vm.Artistas = await _context.Artista
            .Where(a => !a.Excluido && a.NomeArtistico.ToLower().Contains(busca))
            .OrderBy(a => a.NomeArtistico)
            .Select(a => new CardViewModel { Id = a.IdArtista, Titulo = a.NomeArtistico, CapaUrl = a.CaminhoFoto })
            .Take(LimitePorTipo)
            .ToListAsync();

        vm.Albuns = await _context.Album
            .Where(a => !a.Excluido && a.Titulo.ToLower().Contains(busca))
            .OrderBy(a => a.Titulo)
            .Select(a => new CardViewModel { Id = a.IdAlbum, Titulo = a.Titulo, CapaUrl = a.CapaUrl })
            .Take(LimitePorTipo)
            .ToListAsync();

        // só playlists públicas ou do próprio usuário
        vm.Playlists = await _context.Playlist
            .Where(p => !p.Excluido && (p.Publica || p.IdOuvinte == idUsuario)
                        && p.Titulo.ToLower().Contains(busca))
            .OrderBy(p => p.Titulo)
            .Select(p => new CardViewModel { Id = p.IdPlaylist, Titulo = p.Titulo, CapaUrl = p.CaminhoImagemCapa })
            .Take(LimitePorTipo)
            .ToListAsync();

        return View(vm);
    }
}
