using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly MusicHubContext _context;

    public HomeController(MusicHubContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        // Músicas que o usuário ouviu, da mais recente para a mais antiga
        var recentes = await _context.Musica
            .Where(m => !m.Excluido &&
                m.HistoricoMusica.Any(h => h.IdHistoricoNavigation.IdUsuario == idUsuario))
            .OrderByDescending(m => m.HistoricoMusica
                .Where(h => h.IdHistoricoNavigation.IdUsuario == idUsuario)
                .Max(h => h.IdHistoricoNavigation.ReproduzidoEm))
            .Select(m => new CardViewModel { Id = m.IdMusica, Titulo = m.Titulo, CapaUrl = m.CapaUrl })
            .Take(5)
            .ToListAsync();

        // Sem histórico ainda: mostra as últimas músicas cadastradas
        if (recentes.Count == 0)
        {
            recentes = await _context.Musica
                .Where(m => !m.Excluido)
                .OrderByDescending(m => m.IdMusica)
                .Select(m => new CardViewModel { Id = m.IdMusica, Titulo = m.Titulo, CapaUrl = m.CapaUrl })
                .Take(5)
                .ToListAsync();
        }

        var playlists = await _context.Playlist
            .Where(p => p.IdOuvinte == idUsuario && !p.Excluido)
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new CardViewModel { Id = p.IdPlaylist, Titulo = p.Titulo, CapaUrl = p.CaminhoImagemCapa })
            .Take(5)
            .ToListAsync();

        var curtidas = await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && !f.IdMusicaNavigation.Excluido)
            .OrderByDescending(f => f.DataCurtida)
            .Select(f => new CardViewModel
            {
                Id = f.IdMusica,
                Titulo = f.IdMusicaNavigation.Titulo,
                CapaUrl = f.IdMusicaNavigation.CapaUrl
            })
            .Take(5)
            .ToListAsync();

        return View(new HomeViewModel
        {
            Recentes = recentes,
            Playlists = playlists,
            Curtidas = curtidas
        });
    }

    // "Mostrar tudo" das playlists
    public async Task<IActionResult> Playlists()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        var playlists = await _context.Playlist
            .Where(p => p.IdOuvinte == idUsuario && !p.Excluido)
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new CardViewModel { Id = p.IdPlaylist, Titulo = p.Titulo, CapaUrl = p.CaminhoImagemCapa })
            .ToListAsync();

        ViewData["Title"] = "Suas Playlists";
        ViewData["AbreMusica"] = false;

        return View("Lista", playlists);
    }

    // "Mostrar tudo" das músicas curtidas
    public async Task<IActionResult> Curtidas()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        var curtidas = await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && !f.IdMusicaNavigation.Excluido)
            .OrderByDescending(f => f.DataCurtida)
            .Select(f => new CardViewModel
            {
                Id = f.IdMusica,
                Titulo = f.IdMusicaNavigation.Titulo,
                CapaUrl = f.IdMusicaNavigation.CapaUrl
            })
            .ToListAsync();

        ViewData["Title"] = "Músicas Curtidas";
        ViewData["AbreMusica"] = true;

        return View("Lista", curtidas);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
