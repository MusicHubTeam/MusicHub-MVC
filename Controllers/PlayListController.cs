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

    private async Task CarregarMusicasCurtidas()
    {
        ViewBag.favoritos = await _context.Favorito
        .OrderBy(f => f.IdFav)
        .ToListAsync();
    }

    //-------------------------------------------------------------------- Criar ------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Playlist> playlists = await _context.Playlist
        .Include(p => p.IdMusicaNavigation)
        .Include(p => p.IdOuvinteNavigation)
        // .Include(p => p.CaminhoImagemCapa)
        .OrderBy(p => p.Titulo)
        .ToListAsync();

        if (User.IsInRole("Administrador"))
        {
            return View("Playlist", playlists);
        }

        return View("Playlist", playlists);
    }

    [HttpPost]
    public async Task<IActionResult> CriarPlaylist(CriarPlayViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var novaPlaylist = new Playlist
        {
            Titulo = model.Nome,
            Publica = model.Publica

        };
        _context.Playlist.Add(novaPlaylist);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");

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

        // Verifica se a playlist pertence a outro usuário
        if (playlist.IdOuvinte != usuarioLogadoId)
        {
            TempData["Erro"] = "Você não tem permissão para editar a playlist de outro usuário.";
            return RedirectToAction(nameof(Index));
        }

        return View(playlist);
    }

    [HttpPost]
    public async Task<IActionResult> EditarPlaylist(int id, Playlist playlistAtualizada)
    {
        if (id != playlistAtualizada.IdPlaylist)
        {
            return BadRequest();
        }

        int usuarioLogadoId = ObterUsuarioLogadoId();

        // Busca no banco sem rastreamento para conferir o dono real antes de salvar
        var playlistBanco = await _context.Playlist
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlaylist == id);

        if (playlistBanco == null)
        {
            return NotFound();
        }

        // Bloqueia a edição caso alguém tente forçar o envio do formulário para playlist de terceiros
        if (playlistBanco.IdOuvinte != usuarioLogadoId)
        {
            TempData["Erro"] = "Ação negada: esta playlist pertence a outro usuário.";
            return RedirectToAction(nameof(Index));
        }

        if (ModelState.IsValid)
        {
            // Mantém o dono original intacto
            playlistAtualizada.IdOuvinte = playlistBanco.IdOuvinte;

            _context.Update(playlistAtualizada);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Playlist atualizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        return View(playlistAtualizada);
    }

    //-------------------------------------------------------------------- Favoritar ------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Favoritos()
    {
        await CarregarMusicasCurtidas();
        return View(new CurtirMusicaViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Favoritos(CurtirMusicaViewModel model)
    {
        var curtidaExistente = await _context.Favorito
        .FirstOrDefaultAsync(f => f.IdFav == model.IdFav);

        if (curtidaExistente == null)
        {
            Favorito novoFav = new Favorito
            {
                IdMusica = model.IdMusica,
                IdFav = model.IdFav,
                DataCurtida = DateTime.Now
            };

            _context.Favorito.Add(novoFav);
        }
        else
        {
            _context.Favorito.Remove(curtidaExistente);
        }

        await _context.SaveChangesAsync();

        return Ok(new { favoritado = curtidaExistente == null });


    }

    //----------------- buton de ordem aleatoria -------------------------------------
    [HttpGet]
    public async Task<IActionResult> OrdemAleatoria(int id)
    {
        var musicas = await _context.PlaylistMusica // Ajuste para o nome da sua tabela de ligação
            .Where(pm => pm.IdPlaylist == id)
            .Select(pm => pm.IdMusicaNavigation)
            .ToArrayAsync();

        Random.Shared.Shuffle(musicas);

        return View("Detalhes", musicas);
    }

    // //----------------- buton de baixar playlist -------------------------------------


    // //----------------- buton de play -------------------------------------


    // //----------------- parte de mostrar qntas musicas tem no album e os min -------------------------------------


}
