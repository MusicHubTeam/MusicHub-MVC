using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// Playlists do usuário (/Playlist) e músicas curtidas (/Playlist/Curtidas)
[Authorize]
public class PlaylistController : Controller
{
    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _environment;

    public PlaylistController(MusicHubContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private int UsuarioLogadoId()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
        return id;
    }

    // Playlist.IdOuvinte aponta para a tabela Ouvinte; cria a linha se o usuário ainda não tem
    private async Task GarantirOuvinteAsync(int idUsuario)
    {
        if (!await _context.Ouvinte.AnyAsync(o => o.IdOuvinte == idUsuario))
        {
            _context.Ouvinte.Add(new Ouvinte { IdOuvinte = idUsuario });
            await _context.SaveChangesAsync();
        }
    }

    // ---------------------------------------------------------------
    // MINHAS PLAYLISTS
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int idUsuario = UsuarioLogadoId();

        var idsSalvas = _context.PlaylistSalva.Where(s => s.IdOuvinte == idUsuario).Select(s => s.IdPlaylist);

        // as suas e as que você salvou (uma salva some se o dono excluir ou deixar privada)
        var playlists = await _context.Playlist
            .Where(p => !p.Excluido && (p.IdOuvinte == idUsuario || (p.Publica && idsSalvas.Contains(p.IdPlaylist))))
            .OrderByDescending(p => p.IdOuvinte == idUsuario)
            .ThenByDescending(p => p.DataCriacao)
            .ParaCartoes(idUsuario)
            .ToListAsync();

        // playlists públicas de outras pessoas que ainda não foram salvas
        ViewBag.Descobrir = await _context.Playlist
            .Where(p => !p.Excluido && p.Publica && p.IdOuvinte != idUsuario
                && !idsSalvas.Contains(p.IdPlaylist)
                && p.PlaylistMusica.Any(pm => !pm.IdMusicaNavigation.Excluido))
            .OrderByDescending(p => p.DataCriacao)
            .Take(10)
            .ParaCartoes(idUsuario)
            .ToListAsync();

        return View(playlists);
    }

    // ---------------------------------------------------------------
    // SALVAR / REMOVER playlist de outra pessoa
    // ---------------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salvar(int id)
    {
        int idUsuario = UsuarioLogadoId();
        var playlist = await _context.Playlist.AsNoTracking().FirstOrDefaultAsync(p => p.IdPlaylist == id && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte == idUsuario) return RedirectToAction(nameof(Detalhes), new { id });
        if (!playlist.Publica) return Forbid();

        await GarantirOuvinteAsync(idUsuario);

        if (!await _context.PlaylistSalva.AnyAsync(s => s.IdPlaylist == id && s.IdOuvinte == idUsuario))
        {
            _context.PlaylistSalva.Add(new PlaylistSalva { IdPlaylist = id, IdOuvinte = idUsuario, SalvaEm = DateTime.Now });
            await _context.SaveChangesAsync();
        }

        TempData["Sucesso"] = "Playlist salva na sua biblioteca.";
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverSalva(int id)
    {
        int idUsuario = UsuarioLogadoId();
        var salva = await _context.PlaylistSalva.FirstOrDefaultAsync(s => s.IdPlaylist == id && s.IdOuvinte == idUsuario);

        if (salva != null)
        {
            _context.PlaylistSalva.Remove(salva);
            await _context.SaveChangesAsync();
        }

        TempData["Sucesso"] = "Playlist removida da sua biblioteca.";
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    // ---------------------------------------------------------------
    // CRIAR
    // ---------------------------------------------------------------

    [HttpGet]
    public IActionResult Criar() => View("Formulario", new PlaylistFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(PlaylistFormViewModel model)
    {
        var erroCapa = ColecaoHelper.ValidarImagem(model.Capa);
        if (erroCapa != null) ModelState.AddModelError(nameof(model.Capa), erroCapa);

        model.Titulo = model.Titulo?.Trim() ?? string.Empty;
        if (!ModelState.IsValid) return View("Formulario", model);

        int idUsuario = UsuarioLogadoId();
        await GarantirOuvinteAsync(idUsuario);

        var playlist = new Playlist
        {
            IdOuvinte = idUsuario,
            Titulo = model.Titulo,
            Publica = model.Publica,
            CaminhoImagemCapa = await ColecaoHelper.SalvarCapaAsync(model.Capa, _environment.WebRootPath),
            DataCriacao = DateTime.Now,
            Excluido = false
        };

        _context.Playlist.Add(playlist);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist criada! Agora é só adicionar músicas.";
        return RedirectToAction(nameof(Detalhes), new { id = playlist.IdPlaylist });
    }

    // ---------------------------------------------------------------
    // EDITAR / EXCLUIR (só o dono)
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var playlist = await _context.Playlist
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlaylist == id && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte != UsuarioLogadoId()) return Forbid();

        return View("Formulario", new PlaylistFormViewModel
        {
            IdPlaylist = playlist.IdPlaylist,
            Titulo = playlist.Titulo,
            Publica = playlist.Publica,
            CapaAtual = playlist.CaminhoImagemCapa
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(PlaylistFormViewModel model)
    {
        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == model.IdPlaylist && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte != UsuarioLogadoId()) return Forbid();

        var erroCapa = ColecaoHelper.ValidarImagem(model.Capa);
        if (erroCapa != null) ModelState.AddModelError(nameof(model.Capa), erroCapa);

        model.Titulo = model.Titulo?.Trim() ?? string.Empty;
        if (!ModelState.IsValid)
        {
            model.CapaAtual = playlist.CaminhoImagemCapa;
            return View("Formulario", model);
        }

        playlist.Titulo = model.Titulo;
        playlist.Publica = model.Publica;

        var novaCapa = await ColecaoHelper.SalvarCapaAsync(model.Capa, _environment.WebRootPath);
        if (novaCapa != null) playlist.CaminhoImagemCapa = novaCapa;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist atualizada!";
        return RedirectToAction(nameof(Detalhes), new { id = playlist.IdPlaylist });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var playlist = await _context.Playlist.FirstOrDefaultAsync(p => p.IdPlaylist == id && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte != UsuarioLogadoId()) return Forbid();

        playlist.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist excluída.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // DETALHES (dono, ou qualquer um se for pública)
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id, string? busca)
    {
        int idUsuario = UsuarioLogadoId();

        var playlist = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdPlaylist == id && !p.Excluido)
            .Select(p => new
            {
                p.IdPlaylist,
                p.IdOuvinte,
                p.Titulo,
                p.Publica,
                p.CaminhoImagemCapa,
                Dono = p.IdOuvinteNavigation.IdOuvinteNavigation.Nome
            })
            .FirstOrDefaultAsync();

        if (playlist is null) return NotFound();

        bool ehDono = playlist.IdOuvinte == idUsuario;
        if (!ehDono && !playlist.Publica) return Forbid();

        var faixas = await _context.PlaylistMusica
            .Where(pm => pm.IdPlaylist == id && !pm.IdMusicaNavigation.Excluido)
            .OrderBy(pm => pm.OrdemFaixa)
            .ThenBy(pm => pm.DataAdicao)
            .Select(pm => pm.IdMusicaNavigation)
            .ParaFaixas()
            .ToListAsync();

        var vm = new PlaylistDetalhesViewModel
        {
            IdPlaylist = playlist.IdPlaylist,
            Titulo = playlist.Titulo,
            Publica = playlist.Publica,
            Dono = playlist.Dono,
            EhDono = ehDono,
            Salva = !ehDono && await _context.PlaylistSalva.AnyAsync(s => s.IdPlaylist == id && s.IdOuvinte == idUsuario),
            Faixas = faixas,
            Busca = busca,
            CapaUrl = playlist.CaminhoImagemCapa ?? faixas.FirstOrDefault(f => !string.IsNullOrEmpty(f.CapaUrl))?.CapaUrl
        };

        if (ehDono)
        {
            var busca2 = (busca ?? string.Empty).Trim().ToLower();

            vm.Sugestoes = await _context.Musica
                .Where(m => !m.Excluido
                    && !m.PlaylistMusica.Any(pm => pm.IdPlaylist == id)
                    && (busca2 == "" || m.Titulo.ToLower().Contains(busca2)
                        || m.MusicaArtista.Any(ma => ma.IdArtistaNavigation.NomeArtistico.ToLower().Contains(busca2))))
                .OrderBy(m => m.Titulo)
                .ParaFaixas()
                .Take(12)
                .ToListAsync();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica, string? busca)
    {
        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte != UsuarioLogadoId()) return Forbid();

        bool musicaExiste = await _context.Musica.AnyAsync(m => m.IdMusica == idMusica && !m.Excluido);
        bool jaEsta = await _context.PlaylistMusica.AnyAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (musicaExiste && !jaEsta)
        {
            int proxima = (await _context.PlaylistMusica
                .Where(pm => pm.IdPlaylist == idPlaylist)
                .MaxAsync(pm => pm.OrdemFaixa)) ?? 0;

            _context.PlaylistMusica.Add(new PlaylistMusica
            {
                IdPlaylist = idPlaylist,
                IdMusica = idMusica,
                OrdemFaixa = proxima + 1,
                DataAdicao = DateOnly.FromDateTime(DateTime.Today)
            });
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Detalhes), new { id = idPlaylist, busca });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(int idPlaylist, int idMusica)
    {
        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && !p.Excluido);

        if (playlist is null) return NotFound();
        if (playlist.IdOuvinte != UsuarioLogadoId()) return Forbid();

        var item = await _context.PlaylistMusica
            .FirstOrDefaultAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (item != null)
        {
            _context.PlaylistMusica.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Detalhes), new { id = idPlaylist });
    }

    // ---------------------------------------------------------------
    // MÚSICAS CURTIDAS
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Curtidas()
    {
        int idUsuario = UsuarioLogadoId();

        var faixas = await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && !f.IdMusicaNavigation.Excluido)
            .OrderByDescending(f => f.DataCurtida)
            .Select(f => f.IdMusicaNavigation)
            .ParaFaixas()
            .ToListAsync();

        return View("musicasCurtidas", new CurtidasViewModel { Faixas = faixas });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Descurtir(int idMusica)
    {
        int idUsuario = UsuarioLogadoId();

        var favoritos = await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && f.IdMusica == idMusica)
            .ToListAsync();

        if (favoritos.Count > 0)
        {
            _context.Favorito.RemoveRange(favoritos);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Curtidas));
    }
}
