using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// Álbuns: qualquer usuário logado vê; admin e artista criam e editam
[Authorize]
public class AlbumController : Controller
{
    private const string PapeisQueEditam = "Admin,Administrador,Artista";

    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _environment;

    public AlbumController(MusicHubContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private bool PodeEditar => User.IsInRole("Admin") || User.IsInRole("Administrador") || User.IsInRole("Artista");

    // ---------------------------------------------------------------
    // LISTA DE ÁLBUNS
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var albuns = await _context.Album
            .Where(a => !a.Excluido && !a.IdArtistaNavigation.Excluido)
            .OrderBy(a => a.Titulo)
            .Select(a => new CardViewModel
            {
                Id = a.IdAlbum,
                Titulo = a.Titulo,
                CapaUrl = a.CapaUrl,
                Subtitulo = a.IdArtistaNavigation.NomeArtistico,
                Url = "/Album/Detalhes/" + a.IdAlbum
            })
            .ToListAsync();

        ViewBag.PodeEditar = PodeEditar;
        return View(albuns);
    }

    // ---------------------------------------------------------------
    // DETALHES
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id)
    {
        var album = await _context.Album
            .AsNoTracking()
            .Where(a => a.IdAlbum == id && !a.Excluido)
            .Select(a => new AlbumDetalhesViewModel
            {
                IdAlbum = a.IdAlbum,
                IdArtista = a.IdArtista,
                Titulo = a.Titulo,
                Artista = a.IdArtistaNavigation.NomeArtistico,
                CapaUrl = a.CapaUrl,
                DataLancamento = a.DataLancamento
            })
            .FirstOrDefaultAsync();

        if (album is null) return NotFound();

        album.PodeEditar = User.PodeGerenciarArtista(album.IdArtista);
        album.Faixas = await _context.AlbumMusica
            .Where(am => am.IdAlbum == id && !am.IdMusicaNavigation.Excluido)
            .OrderBy(am => am.OrdemFaixa)
            .Select(am => am.IdMusicaNavigation)
            .ParaFaixas()
            .ToListAsync();

        return View(album);
    }

    // ---------------------------------------------------------------
    // CRIAR
    // ---------------------------------------------------------------

    [HttpGet]
    [Authorize(Roles = PapeisQueEditam)]
    public async Task<IActionResult> Criar(int? artista)
    {
        await CarregarOpcoesAsync();
        return View("Formulario", new AlbumFormViewModel { IdArtista = ArtistaRestrito ?? artista ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = PapeisQueEditam)]
    public async Task<IActionResult> Criar(AlbumFormViewModel model)
    {
        if (!User.PodeGerenciarArtista(model.IdArtista)) return Forbid();
        await ValidarAsync(model);

        if (!ModelState.IsValid)
        {
            await CarregarOpcoesAsync();
            return View("Formulario", model);
        }

        var album = new Album
        {
            IdArtista = model.IdArtista,
            Titulo = model.Titulo.Trim(),
            DataLancamento = model.DataLancamento,
            CapaUrl = await ColecaoHelper.SalvarCapaAsync(model.Capa, _environment.WebRootPath),
            Excluido = false
        };

        await DefinirFaixasAsync(album, model);

        _context.Album.Add(album);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Álbum criado!";
        return RedirectToAction(nameof(Detalhes), new { id = album.IdAlbum });
    }

    // ---------------------------------------------------------------
    // EDITAR
    // ---------------------------------------------------------------

    [HttpGet]
    [Authorize(Roles = PapeisQueEditam)]
    public async Task<IActionResult> Editar(int id)
    {
        var album = await _context.Album
            .AsNoTracking()
            .Include(a => a.AlbumMusica)
            .FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);

        if (album is null) return NotFound();
        if (!User.PodeGerenciarArtista(album.IdArtista)) return Forbid();

        await CarregarOpcoesAsync();
        return View("Formulario", new AlbumFormViewModel
        {
            IdAlbum = album.IdAlbum,
            IdArtista = album.IdArtista,
            Titulo = album.Titulo,
            DataLancamento = album.DataLancamento,
            CapaAtual = album.CapaUrl,
            Musicas = album.AlbumMusica.OrderBy(am => am.OrdemFaixa).Select(am => am.IdMusica).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = PapeisQueEditam)]
    public async Task<IActionResult> Editar(AlbumFormViewModel model)
    {
        var album = await _context.Album
            .Include(a => a.AlbumMusica)
            .FirstOrDefaultAsync(a => a.IdAlbum == model.IdAlbum && !a.Excluido);

        if (album is null) return NotFound();

        // precisa gerenciar o artista atual do álbum e também o novo, se trocar
        if (!User.PodeGerenciarArtista(album.IdArtista) || !User.PodeGerenciarArtista(model.IdArtista)) return Forbid();

        await ValidarAsync(model);

        if (!ModelState.IsValid)
        {
            model.CapaAtual = album.CapaUrl;
            await CarregarOpcoesAsync();
            return View("Formulario", model);
        }

        album.IdArtista = model.IdArtista;
        album.Titulo = model.Titulo.Trim();
        album.DataLancamento = model.DataLancamento;

        var novaCapa = await ColecaoHelper.SalvarCapaAsync(model.Capa, _environment.WebRootPath);
        if (novaCapa != null) album.CapaUrl = novaCapa;

        await DefinirFaixasAsync(album, model);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Álbum atualizado!";
        return RedirectToAction(nameof(Detalhes), new { id = album.IdAlbum });
    }

    // ---------------------------------------------------------------
    // EXCLUIR (marca como excluído)
    // ---------------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = PapeisQueEditam)]
    public async Task<IActionResult> Excluir(int id)
    {
        var album = await _context.Album.FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);
        if (album is null) return NotFound();
        if (!User.PodeGerenciarArtista(album.IdArtista)) return Forbid();

        album.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Álbum excluído.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // APOIO
    // ---------------------------------------------------------------

    // artista (que não é admin) só enxerga o próprio perfil
    private int? ArtistaRestrito => User.EhAdmin() ? null : User.IdArtista();

    private async Task CarregarOpcoesAsync()
    {
        var restrito = ArtistaRestrito;
        ViewBag.Artistas = await _context.Artista
            .Where(a => !a.Excluido && (restrito == null || a.IdArtista == restrito))
            .OrderBy(a => a.NomeArtistico)
            .ToListAsync();

        // cada música com os ids dos artistas, para a tela mostrar só as do artista escolhido
        var musicas = await _context.Musica
            .Where(m => !m.Excluido)
            .OrderBy(m => m.Titulo)
            .Select(m => new
            {
                m.IdMusica,
                m.Titulo,
                Artistas = m.MusicaArtista.Select(ma => new { ma.IdArtista, ma.IdArtistaNavigation.NomeArtistico }).ToList()
            })
            .ToListAsync();

        ViewBag.Musicas = musicas
            .Select(m => new MusicaOpcaoViewModel
            {
                IdMusica = m.IdMusica,
                Titulo = m.Titulo,
                IdsArtistas = m.Artistas.Select(a => a.IdArtista).ToList(),
                Artistas = string.Join(", ", m.Artistas.Select(a => a.NomeArtistico))
            })
            .ToList();
    }

    private async Task ValidarAsync(AlbumFormViewModel model)
    {
        var erroCapa = ColecaoHelper.ValidarImagem(model.Capa);
        if (erroCapa != null) ModelState.AddModelError(nameof(model.Capa), erroCapa);

        if (model.IdArtista > 0 && !await _context.Artista.AnyAsync(a => a.IdArtista == model.IdArtista && !a.Excluido))
            ModelState.AddModelError(nameof(model.IdArtista), "Esse artista não existe.");
    }

    // atualiza as faixas do álbum na ordem marcada; só entram músicas do artista do álbum
    private async Task DefinirFaixasAsync(Album album, AlbumFormViewModel model)
    {
        var ids = model.Musicas.Distinct().ToList();

        var validas = ids.Count == 0
            ? new List<int>()
            : await _context.MusicaArtista
                .Where(ma => ma.IdArtista == model.IdArtista && ids.Contains(ma.IdMusica) && !ma.IdMusicaNavigation.Excluido)
                .Select(ma => ma.IdMusica)
                .ToListAsync();

        var ordenadas = ids.Where(validas.Contains).ToList();

        // tira as que foram desmarcadas
        foreach (var antiga in album.AlbumMusica.Where(am => !ordenadas.Contains(am.IdMusica)).ToList())
        {
            album.AlbumMusica.Remove(antiga);
            _context.AlbumMusica.Remove(antiga);
        }

        // atualiza a ordem das que ficaram e adiciona as novas
        for (int i = 0; i < ordenadas.Count; i++)
        {
            var existente = album.AlbumMusica.FirstOrDefault(am => am.IdMusica == ordenadas[i]);
            if (existente != null) existente.OrdemFaixa = i + 1;
            else album.AlbumMusica.Add(new AlbumMusica { IdMusica = ordenadas[i], OrdemFaixa = i + 1 });
        }
    }
}
