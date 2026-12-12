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

    // Cartão de música: capa, nome e artistas embaixo
    private static CardViewModel CartaoMusica(FaixaViewModel f) => new()
    {
        Id = f.IdMusica,
        Titulo = f.Titulo,
        CapaUrl = f.CapaUrl,
        Subtitulo = ColecaoHelper.NomesDosArtistas(f.Artistas),
        Url = $"/playing/{f.IdMusica}"
    };

    public async Task<IActionResult> Index()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        // Só o que o usuário já ouviu; sem histórico a seção nem aparece
        var recentes = (await _context.Musica
            .OuvidasPor(idUsuario)
            .ParaFaixas()
            .Take(5)
            .ToListAsync())
            .Select(CartaoMusica)
            .ToList();

        // botão "Ouça agora" do banner: a última ouvida ou, se não houver, a música mais nova
        var destaque = recentes.FirstOrDefault()?.Id
            ?? await _context.Musica
                .Where(m => !m.Excluido)
                .OrderByDescending(m => m.IdMusica)
                .Select(m => (int?)m.IdMusica)
                .FirstOrDefaultAsync();

        // sorteio: embaralha os ids das músicas que têm áudio e carrega só as escolhidas
        var todas = await _context.Musica
            .Where(m => !m.Excluido && m.CaminhoAudio != null && m.CaminhoAudio != "")
            .Select(m => m.IdMusica)
            .ToArrayAsync();
        Random.Shared.Shuffle(todas);
        var sorteadas = todas.Take(5).ToList();

        var aleatorias = (await _context.Musica
            .Where(m => sorteadas.Contains(m.IdMusica))
            .ParaFaixas()
            .ToListAsync())
            .OrderBy(f => sorteadas.IndexOf(f.IdMusica))
            .Select(CartaoMusica)
            .ToList();

        var artistas = await _context.Artista
            .Where(a => !a.Excluido)
            .OrderByDescending(a => a.Seguidor)
            .ThenBy(a => a.NomeArtistico)
            .Select(a => new CardViewModel
            {
                Id = a.IdArtista,
                Titulo = a.NomeArtistico,
                CapaUrl = a.CaminhoFoto,
                Subtitulo = "Artista",
                Url = "/Artista/Perfil/" + a.IdArtista
            })
            .Take(10)
            .ToListAsync();

        var playlists = await _context.Playlist
            .Where(p => p.IdOuvinte == idUsuario && !p.Excluido)
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new CardViewModel
            {
                Id = p.IdPlaylist,
                Titulo = p.Titulo,
                // sem capa própria, usa a capa da primeira música
                CapaUrl = p.CaminhoImagemCapa ?? p.PlaylistMusica
                    .OrderBy(pm => pm.OrdemFaixa)
                    .Select(pm => pm.IdMusicaNavigation.CapaUrl)
                    .FirstOrDefault(),
                Subtitulo = ColecaoHelper.RotuloMusicas(p.PlaylistMusica.Count(pm => !pm.IdMusicaNavigation.Excluido)),
                Url = "/Playlist/Detalhes/" + p.IdPlaylist
            })
            .Take(5)
            .ToListAsync();

        var curtidas = (await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && !f.IdMusicaNavigation.Excluido)
            .OrderByDescending(f => f.DataCurtida)
            .Select(f => f.IdMusicaNavigation)
            .ParaFaixas()
            .Take(5)
            .ToListAsync())
            .Select(CartaoMusica)
            .ToList();

        var albuns = await _context.Album
            .Where(a => !a.Excluido)
            .OrderByDescending(a => a.IdAlbum)
            .Select(a => new CardViewModel
            {
                Id = a.IdAlbum,
                Titulo = a.Titulo,
                CapaUrl = a.CapaUrl,
                Subtitulo = a.IdArtistaNavigation.NomeArtistico,
                Url = "/Album/Detalhes/" + a.IdAlbum
            })
            .Take(5)
            .ToListAsync();

        return View(new HomeViewModel
        {
            Recentes = recentes,
            IdDestaque = destaque,
            Aleatorias = aleatorias,
            Artistas = artistas,
            Playlists = playlists,
            Curtidas = curtidas,
            Albuns = albuns
        });
    }

    // "Mostrar tudo" das recentes: GET /Home/Recentes
    public async Task<IActionResult> Recentes()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);

        var faixas = await _context.Musica
            .OuvidasPor(idUsuario)
            .ParaFaixas()
            .Take(50)
            .ToListAsync();

        return View(faixas);
    }

    // Os links antigos continuam funcionando
    public IActionResult Playlists() => RedirectToAction("Index", "Playlist");

    public IActionResult Curtidas() => RedirectToAction("Curtidas", "Playlist");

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
