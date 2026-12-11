using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

// [Authorize(Roles = "Administrador, Ouvinte")]
public class PlaylistController : Controller
{
    private readonly MusicHubContext _context;

    public PlaylistController(MusicHubContext context)
    {
        _context = context;
    }

    private int ObterUsuarioLogadoId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out int id) ? id : 0;
    }

    //-------------------------------------------------------------------- Criar ------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index(int? id = null)
    {
        ViewBag.PlaylistSelecionadaId = id;

        List<Playlist> playlists = await _context.Playlist
            .Where(p => !p.Excluido)
            .Include(p => p.IdOuvinteNavigation)
                .ThenInclude(o => o.IdOuvinteNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.MusicaArtista)
                        .ThenInclude(ma => ma.IdArtistaNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.AlbumMusica)
                        .ThenInclude(am => am.IdAlbumNavigation)
            .OrderBy(p => p.Titulo)
            .ToListAsync();

        int usuarioLogadoId = ObterUsuarioLogadoId();
        ViewBag.MusicasCurtidasIds = await _context.Favorito
            .Where(f => f.IdOuvinte == usuarioLogadoId)
            .Select(f => f.IdMusica)
            .ToListAsync();

        return View("Playlist", playlists);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarPlaylist(CriarPlayViewModel? model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Nome))
        {
            TempData["ErroPlaylist"] = "Não foi possível ler os dados do formulário. Verifique o nome da playlist.";
            return RedirectToAction("Index");
        }

        var idOuvinte = ObterUsuarioLogadoId();

        if (idOuvinte == 0)
        {
            TempData["ErroPlaylist"] = "Você precisa estar logado para criar uma playlist.";
            return RedirectToAction("Index");
        }

        var ouvinteExiste = await _context.Ouvinte.AnyAsync(o => o.IdOuvinte == idOuvinte);

        if (!ouvinteExiste)
        {
            // Cria o perfil de Ouvinte automaticamente caso o usuário exista na tabela Usuario mas ainda não na Ouvinte
            var novoOuvinte = new Ouvinte
            {
                IdOuvinte = idOuvinte,
                EmailVerif = true
            };
            _context.Ouvinte.Add(novoOuvinte);
            await _context.SaveChangesAsync();
        }

        var novaPlaylist = new Playlist
        {
            Titulo = model.Nome,
            Publica = model.Publica,
            IdOuvinte = idOuvinte,
            DataCriacao = DateTime.Now,
            Excluido = false
        };

        _context.Playlist.Add(novaPlaylist);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = novaPlaylist.IdPlaylist });
    }
    //-------------------------------------------------------------------- Editar ------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> EditarPlaylist(int id)
    {
        int usuarioLogadoId = ObterUsuarioLogadoId();

        var playlist = await _context.Playlist.FindAsync(id);

        if (playlist == null)
        {
            return NotFound();
        }

        if (playlist.IdOuvinte != usuarioLogadoId)
        {
            TempData["Erro"] = "Você não tem permissão para editar a playlist de outro usuário.";
            return RedirectToAction(nameof(Index));
        }

        return View(playlist);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarPlaylist(int id, Playlist playlistAtualizada)
    {
        if (id != playlistAtualizada.IdPlaylist)
        {
            return BadRequest();
        }

        int usuarioLogadoId = ObterUsuarioLogadoId();
        var playlistBanco = await _context.Playlist.FindAsync(id);

        if (playlistBanco == null)
        {
            return NotFound();
        }

        if (playlistBanco.IdOuvinte != usuarioLogadoId)
        {
            TempData["ErroPlaylist"] = "Ação negada: esta playlist pertence a outro usuário.";
            return RedirectToAction(nameof(Index), new { id });
        }

        if (string.IsNullOrWhiteSpace(playlistAtualizada.Titulo))
        {
            TempData["ErroPlaylist"] = "O nome da playlist não pode ficar em branco.";
            return RedirectToAction(nameof(Index), new { id });
        }

        playlistBanco.Titulo = playlistAtualizada.Titulo;
        playlistBanco.Publica = playlistAtualizada.Publica;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id });
    }


    //-------------------------------------------------------------------- Excluir ------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirPlaylist(int id)
    {
        int usuarioLogadoId = ObterUsuarioLogadoId();

        var playlist = await _context.Playlist
            .Include(p => p.PlaylistMusica)
            .FirstOrDefaultAsync(p => p.IdPlaylist == id);

        if (playlist == null)
        {
            return NotFound();
        }

        if (playlist.IdOuvinte != usuarioLogadoId)
        {
            TempData["Erro"] = "Você não tem permissão para excluir a playlist de outro usuário.";
            return RedirectToAction(nameof(Index));
        }

        if (playlist.PlaylistMusica.Any())
        {
            _context.PlaylistMusica.RemoveRange(playlist.PlaylistMusica);
        }

        _context.Playlist.Remove(playlist);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist excluída com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    //-------------------------------------------------------------------- Favoritar ------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> MusicasCurtidas()
    {
        int usuarioLogadoId = ObterUsuarioLogadoId();

        var favoritos = await _context.Favorito
            .Include(f => f.IdMusicaNavigation)
                .ThenInclude(m => m.MusicaArtista)
                    .ThenInclude(ma => ma.IdArtistaNavigation)
            .Include(f => f.IdMusicaNavigation)
                .ThenInclude(m => m.AlbumMusica)
                    .ThenInclude(am => am.IdAlbumNavigation)
            .Where(f => f.IdOuvinte == usuarioLogadoId)
            .OrderByDescending(f => f.DataCurtida)
            .ToListAsync();

        return View(favoritos);
    }

    [HttpPost]
    public async Task<IActionResult> AlternarCurtida(int idMusica, string? returnUrl = null)
    {
        int usuarioLogadoId = ObterUsuarioLogadoId();
        if (usuarioLogadoId == 0) return Unauthorized();

        var favoritoExistente = await _context.Favorito
            .FirstOrDefaultAsync(f => f.IdOuvinte == usuarioLogadoId && f.IdMusica == idMusica);

        if (favoritoExistente != null)
        {
            _context.Favorito.Remove(favoritoExistente);
        }
        else
        {
            var musica = await _context.Musica.FindAsync(idMusica);
            if (musica == null) return NotFound();

            var novoFavorito = new Favorito
            {
                IdOuvinte = usuarioLogadoId,
                IdMusica = idMusica,
                CapaUrl = musica.CapaUrl,
                DataCurtida = DateTime.Now
            };

            _context.Favorito.Add(novoFavorito);
        }

        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(MusicasCurtidas));
    }

    //-------------------------------------------------------------------- Detalhes ------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id)
    {
        var playlist = await _context.Playlist
            .Include(p => p.IdOuvinteNavigation)
                .ThenInclude(o => o.IdOuvinteNavigation)
            .Include(p => p.IdMusicaNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.MusicaArtista)
                        .ThenInclude(ma => ma.IdArtistaNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.AlbumMusica)
                        .ThenInclude(am => am.IdAlbumNavigation)
            .FirstOrDefaultAsync(p => p.IdPlaylist == id);

        if (playlist == null)
        {
            return NotFound();
        }

        return View(playlist);
    }
}
