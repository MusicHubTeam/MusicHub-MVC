using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class ArtistaController : Controller
{
    private readonly MusicHubContext _context;

    public ArtistaController(MusicHubContext context)
    {
        _context = context;
    }

    private async Task CarregarGeneros()
    {
        ViewBag.Generos = await _context.Genero
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    // Mantém a rota de cadastro que já existia no projeto.
    [Authorize(Roles = "Artista, Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        await CarregarGeneros();
        return View();
    }

    // Perfil público e dinâmico: /Artista/Perfil/{id}
    [HttpGet]
    public async Task<IActionResult> Perfil(int id)
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdArtista == id && !a.Excluido);

        if (artista == null)
            return NotFound();

        var idsMusicas = _context.MusicaArtista
            .Where(ma => ma.IdArtista == id)
            .Select(ma => ma.IdMusica);

        var totalSeguidores = await _context.ArtistaSeguidor
            .CountAsync(s => s.IdArtista == id);

        // Cada linha de Historico_Musica representa uma reprodução registrada.
        var totalReproducoes = await _context.HistoricoMusica
            .CountAsync(hm => idsMusicas.Contains(hm.IdMusica));

        var musicasPopulares = await _context.Musica
            .AsNoTracking()
            .Where(m => idsMusicas.Contains(m.IdMusica) && !m.Excluido)
            .Select(m => new MusicaPerfilArtistaViewModel
            {
                IdMusica = m.IdMusica,
                Titulo = m.Titulo,
                CapaUrl = m.CapaUrl,
                DataLancamento = m.DataLancamento,
                Reproducoes = m.HistoricoMusica.Count()
            })
            .OrderByDescending(m => m.Reproducoes)
            .ThenBy(m => m.Titulo)
            .Take(5)
            .ToListAsync();

        var ultimoLancamento = await _context.Musica
            .AsNoTracking()
            .Where(m => idsMusicas.Contains(m.IdMusica) && !m.Excluido)
            .OrderByDescending(m => m.DataLancamento)
            .Select(m => new MusicaPerfilArtistaViewModel
            {
                IdMusica = m.IdMusica,
                Titulo = m.Titulo,
                CapaUrl = m.CapaUrl,
                DataLancamento = m.DataLancamento,
                Reproducoes = m.HistoricoMusica.Count()
            })
            .FirstOrDefaultAsync();

        var seguindo = false;
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
        {
            seguindo = await _context.ArtistaSeguidor
                .AnyAsync(s => s.IdArtista == id && s.IdOuvinte == usuarioId);
        }

        return View(new ArtistaPerfilViewModel
        {
            IdArtista = artista.IdArtista,
            NomeArtistico = artista.NomeArtistico,
            Biografia = artista.Biografia,
            EmailVerif = artista.EmailVerif,
            TotalSeguidores = totalSeguidores,
            TotalReproducoes = totalReproducoes,
            Seguindo = seguindo,
            UltimoLancamento = ultimoLancamento,
            MusicasPopulares = musicasPopulares
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seguir(int id)
    {
        if (!await _context.Artista.AnyAsync(a => a.IdArtista == id && !a.Excluido))
            return NotFound();

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
            return Challenge();

        // Ouvinte é uma especialização de Usuario e compartilha o mesmo ID.
        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdOuvinte == usuarioId);

        if (ouvinte == null)
        {
            ouvinte = new Ouvinte { IdOuvinte = usuarioId };
            _context.Ouvinte.Add(ouvinte);
            await _context.SaveChangesAsync();
        }

        var jaSegue = await _context.ArtistaSeguidor
            .AnyAsync(s => s.IdArtista == id && s.IdOuvinte == ouvinte.IdOuvinte);

        if (!jaSegue)
        {
            _context.ArtistaSeguidor.Add(new ArtistaSeguidor
            {
                IdArtista = id,
                IdOuvinte = ouvinte.IdOuvinte,
                SeguidoEm = DateTime.Now
            });
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Você começou a seguir este artista.";
        }

        return RedirectToAction(nameof(Perfil), new { id });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeixarDeSeguir(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
            return Challenge();

        var relacionamento = await _context.ArtistaSeguidor
            .FirstOrDefaultAsync(s => s.IdArtista == id && s.IdOuvinte == usuarioId);

        if (relacionamento != null)
        {
            _context.ArtistaSeguidor.Remove(relacionamento);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Você deixou de seguir este artista.";
        }

        return RedirectToAction(nameof(Perfil), new { id });
    }
}
