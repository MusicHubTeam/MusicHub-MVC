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
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
            .OrderBy(p => p.Titulo)
            .ToListAsync();

        // Pega a playlist exibida na tela para calcular quantidade e tempo total
        var playlistAtual = playlists.FirstOrDefault();
        int totalMusicas = 0;
        string duracaoFormatada = "0 min";

        if (playlistAtual != null && playlistAtual.PlaylistMusica.Any())
        {
            var musicasAtivas = playlistAtual.PlaylistMusica
                .Select(pm => pm.IdMusicaNavigation)
                .Where(m => m != null && !m.Excluido)
                .ToList();

            totalMusicas = musicasAtivas.Count;

            // Soma os valores de DuracaoSeg (TimeOnly?) convertendo para TimeSpan
            TimeSpan tempoTotal = TimeSpan.Zero;
            foreach (var musica in musicasAtivas)
            {
                if (musica.DuracaoSeg.HasValue)
                {
                    tempoTotal += musica.DuracaoSeg.Value.ToTimeSpan();
                }
            }

            // Formata igual ao seu layout (ex: "3h 10min" ou apenas "45 min")
            int horas = (int)tempoTotal.TotalHours;
            int minutos = tempoTotal.Minutes;

            duracaoFormatada = horas > 0
                ? $"{horas}h {minutos}min"
                : $"{minutos} min";
        }

        ViewBag.TotalMusicas = totalMusicas;
        ViewBag.DuracaoTotal = duracaoFormatada;

        // ... mantém aqui o código de PermiteOffline e PlaylistsOfflineIds que já fizemos ...
        int usuarioId = ObterUsuarioLogadoId();
        bool permiteOffline = false;
        List<int> playlistsOfflineIds = new List<int>();

        if (usuarioId > 0)
        {
            permiteOffline = await _context.Assinatura
                .Include(a => a.IdPlanoNavigation)
                .AnyAsync(a => a.IdUsuario == usuarioId
                            && (a.DataFinal == null || a.DataFinal >= DateTime.Now)
                            && a.IdPlanoNavigation.ModoOffline);

            playlistsOfflineIds = await _context.PlaylistOffline
                .Where(po => po.IdUsuario == usuarioId)
                .Select(po => po.IdPlaylist)
                .ToListAsync();
        }

        ViewBag.PermiteOffline = permiteOffline;
        ViewBag.PlaylistsOfflineIds = playlistsOfflineIds;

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

    //----------------- buton de baixar playlist -------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SalvarOffline(int playlistId)
    {
        int usuarioId = ObterUsuarioLogadoId();

        if (usuarioId == 0)
        {
            TempData["Erro"] = "Você precisa estar logado para baixar playlists.";
            return RedirectToAction(nameof(Index));
        }

        // 1. Verifica se o usuário tem uma assinatura ativa com ModoOffline = true
        bool permiteOffline = await _context.Assinatura
            .Include(a => a.IdPlanoNavigation)
            .AnyAsync(a => a.IdUsuario == usuarioId
                        && (a.DataFinal == null || a.DataFinal >= DateTime.Now)
                        && a.IdPlanoNavigation.ModoOffline);

        if (!permiteOffline)
        {
            TempData["Erro"] = "Seu plano atual não inclui o Modo Offline.";
            return RedirectToAction(nameof(Index));
        }

        // 2. Salva ou remove a playlist offline no banco (usando PlaylistOffline no singular)
        var jaSalva = await _context.PlaylistOffline
            .FirstOrDefaultAsync(p => p.IdPlaylist == playlistId && p.IdUsuario == usuarioId);

        if (jaSalva == null)
        {
            _context.PlaylistOffline.Add(new PlaylistOffline
            {
                IdUsuario = usuarioId,
                IdPlaylist = playlistId,
                DataSalvamento = DateTime.Now
            });
            TempData["Sucesso"] = "Playlist salva no Modo Offline!";
        }
        else
        {
            _context.PlaylistOffline.Remove(jaSalva);
            TempData["Info"] = "Playlist removida do Modo Offline.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    //----------------- buton de play -------------------------------------
    [HttpGet]
    public async Task<IActionResult> TocarPlaylist(int id)
    {
        var musicas = await _context.PlaylistMusica
            .Where(pm => pm.IdPlaylist == id)
            .Include(pm => pm.IdMusicaNavigation)
            .Select(pm => new
            {
                idMusica = pm.IdMusicaNavigation.IdMusica,
                titulo = pm.IdMusicaNavigation.Titulo,
                arquivo = pm.IdMusicaNavigation.CaminhoArquivo,
                capa = pm.IdMusicaNavigation.CapaUrl
            })
            .ToListAsync();

        if (!musicas.Any())
        {
            return NotFound(new { mensagem = "Esta playlist ainda não possui músicas." });
        }

        return Ok(musicas);
    }    

}
