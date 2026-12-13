using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using System.Diagnostics;


namespace MusicHub.Controllers

{
    [Authorize]
    public class ArtistaController : Controller
    {
    
      private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _environment;

    // papéis: só admin lista, cadastra e exclui; o artista edita (e vê o painel) do próprio perfil
    private const string SoAdmin = "Admin,Administrador";
    private const string AdminOuArtista = "Admin,Administrador,Artista";

    private int UsuarioLogadoId()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
        return id;
    }

    private static readonly string[] ExtensoesPermitidas =
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public ArtistaController(
        MusicHubContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

      private async Task CarregarGeneros()
    {
        ViewBag.Generos = await _context.Genero
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    // ---------------------------------------------------------------
    // BANNER DO ARTISTA (arquivo em wwwroot/imgs/banners-artistas, caminho na coluna CaminhoBanner)
    // ---------------------------------------------------------------
    private const string PastaBanners = "imgs/banners-artistas";
    private const string PastaFotos = "imgs/fotos-artistas";

    private void ValidarBanner(IFormFile? banner, string campo)
    {
        if (banner is not { Length: > 0 }) return;

        var ext = Path.GetExtension(banner.FileName).ToLowerInvariant();
        if (!ExtensoesPermitidas.Contains(ext) || !banner.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError(campo, "Envie uma imagem JPG, PNG ou WEBP.");
        else if (banner.Length > 8 * 1024 * 1024)
            ModelState.AddModelError(campo, "A imagem pode ter no máximo 8 MB.");
    }

    // grava o arquivo novo, apaga o antigo e devolve o caminho; null se não enviou nada
    private async Task<string?> SalvarImagemAsync(IFormFile? banner, string? caminhoAntigo, string pastaRelativa)
    {
        if (banner is not { Length: > 0 }) return null;

        var pasta = Path.Combine(_environment.WebRootPath, pastaRelativa);
        Directory.CreateDirectory(pasta);

        var nome = Guid.NewGuid() + Path.GetExtension(banner.FileName).ToLowerInvariant();
        await using (var stream = System.IO.File.Create(Path.Combine(pasta, nome)))
            await banner.CopyToAsync(stream);

        if (!string.IsNullOrEmpty(caminhoAntigo))
        {
            var antigo = Path.GetFullPath(Path.Combine(_environment.WebRootPath, caminhoAntigo.TrimStart('/')));
            // só apaga se estiver mesmo dentro da pasta de banners
            if (antigo.StartsWith(Path.GetFullPath(pasta) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                && System.IO.File.Exists(antigo))
                System.IO.File.Delete(antigo);
        }

        return $"/{pastaRelativa}/{nome}";
    }

    private async Task<string> GerarCodigoUnicoAsync()
    {
        string codigo;
        do
        {
            codigo = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
        } while (await _context.Artista.AnyAsync(a => a.CodVerifEmail == codigo));
        return codigo;
    }

    // "Mostrar todos" da home: /Artista/Todos
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Todos()
    {
        var artistas = await _context.Artista
            .AsNoTracking()
            .Where(a => !a.Excluido)
            .OrderBy(a => a.NomeArtistico)
            .Select(a => new MusicHub.ViewModels.CardViewModel
            {
                Id = a.IdArtista,
                Titulo = a.NomeArtistico,
                CapaUrl = a.CaminhoFoto,
                Subtitulo = "Artista",
                Url = "/Artista/Perfil/" + a.IdArtista
            })
            .ToListAsync();

        return View(artistas);
    }

    // Página pública do artista: /Artista/Perfil/5 (o player linka para cá)
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Perfil(int id)
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .Select(a => new MusicHub.ViewModels.ArtistaPerfilViewModel
            {
                IdArtista = a.IdArtista,
                NomeArtistico = a.NomeArtistico,
                Biografia = a.Biografia,
                CaminhoBanner = a.CaminhoBanner,
                TotalSeguidores = a.Seguidor,
                TotalReproducoes = a.Visualicao
            })
            .FirstOrDefaultAsync();

        if (artista is null) return NotFound();

        artista.PodeGerenciar = User.PodeGerenciarArtista(id);
        artista.Seguindo = User.Identity?.IsAuthenticated == true
            && await _context.ArtistaSeguidor.AnyAsync(s => s.IdArtista == id && s.IdOuvinte == UsuarioLogadoId());

        var musicas = await _context.MusicaArtista
            .AsNoTracking()
            .Where(ma => ma.IdArtista == id && !ma.IdMusicaNavigation.Excluido)
            .Select(ma => new MusicHub.ViewModels.MusicaPerfilArtistaViewModel
            {
                IdMusica = ma.IdMusica,
                Titulo = ma.IdMusicaNavigation.Titulo,
                CapaUrl = ma.IdMusicaNavigation.CapaUrl,
                DataLancamento = ma.IdMusicaNavigation.DataLancamento,
                Reproducoes = ma.IdMusicaNavigation.HistoricoMusica.Count()
            })
            .ToListAsync();

        artista.MusicasPopulares = musicas
            .OrderByDescending(m => m.Reproducoes)
            .ThenBy(m => m.Titulo)
            .Take(5)
            .ToList();
        artista.UltimoLancamento = musicas
            .Where(m => m.DataLancamento != null)
            .OrderByDescending(m => m.DataLancamento)
            .FirstOrDefault();

        artista.Albuns = await _context.Album
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .OrderByDescending(a => a.DataLancamento)
            .ThenByDescending(a => a.IdAlbum)
            .Select(a => new MusicHub.ViewModels.CardViewModel
            {
                Id = a.IdAlbum,
                Titulo = a.Titulo,
                CapaUrl = a.CapaUrl,
                Subtitulo = a.DataLancamento != null ? "Álbum • " + a.DataLancamento.Value.Year : "Álbum",
                Url = "/Album/Detalhes/" + a.IdAlbum
            })
            .ToListAsync();

        return View(artista);
    }

    // ---------------------------------------------------------------
    // SEGUIR / DEIXAR DE SEGUIR (qualquer usuário logado)
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seguir(int id)
    {
        int idUsuario = UsuarioLogadoId();
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id && !a.Excluido);
        if (artista is null) return NotFound();

        // Artista_Seguidor aponta para a tabela Ouvinte; cria a linha se o usuário ainda não tem
        if (!await _context.Ouvinte.AnyAsync(o => o.IdOuvinte == idUsuario))
        {
            _context.Ouvinte.Add(new Ouvinte { IdOuvinte = idUsuario });
            await _context.SaveChangesAsync();
        }

        if (!await _context.ArtistaSeguidor.AnyAsync(s => s.IdArtista == id && s.IdOuvinte == idUsuario))
        {
            _context.ArtistaSeguidor.Add(new ArtistaSeguidor { IdArtista = id, IdOuvinte = idUsuario, SeguidoEm = DateTime.Now });
            await _context.SaveChangesAsync();
        }

        await AtualizarSeguidoresAsync(artista);
        return RedirectToAction(nameof(Perfil), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeixarDeSeguir(int id)
    {
        int idUsuario = UsuarioLogadoId();
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id && !a.Excluido);
        if (artista is null) return NotFound();

        var relacao = await _context.ArtistaSeguidor
            .FirstOrDefaultAsync(s => s.IdArtista == id && s.IdOuvinte == idUsuario);

        if (relacao != null)
        {
            _context.ArtistaSeguidor.Remove(relacao);
            await _context.SaveChangesAsync();
        }

        await AtualizarSeguidoresAsync(artista);
        return RedirectToAction(nameof(Perfil), new { id });
    }

    // o contador da tabela Artista sempre acompanha as linhas de Artista_Seguidor
    private async Task AtualizarSeguidoresAsync(Artista artista)
    {
        artista.Seguidor = await _context.ArtistaSeguidor.CountAsync(s => s.IdArtista == artista.IdArtista);
        await _context.SaveChangesAsync();
    }

    // ---------------------------------------------------------------
    // PAINEL DO ARTISTA (/Artista/Painel) - só quem gerencia um artista
    // ---------------------------------------------------------------
    [Authorize(Roles = "Artista")]
    [HttpGet]
    public async Task<IActionResult> Painel()
    {
        var id = User.IdArtista();
        if (id is null) return Forbid();

        var painel = await _context.Artista
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .Select(a => new MusicHub.ViewModels.PainelArtistaViewModel
            {
                IdArtista = a.IdArtista,
                NomeArtistico = a.NomeArtistico,
                CaminhoBanner = a.CaminhoBanner,
                Reproducoes = a.Visualicao
            })
            .FirstOrDefaultAsync();

        if (painel is null) return NotFound();

        painel.Seguidores = await _context.ArtistaSeguidor.CountAsync(s => s.IdArtista == id);

        painel.Musicas = await _context.MusicaArtista
            .AsNoTracking()
            .Where(ma => ma.IdArtista == id && !ma.IdMusicaNavigation.Excluido)
            .OrderByDescending(ma => ma.IdMusicaNavigation.HistoricoMusica.Count())
            .ThenBy(ma => ma.IdMusicaNavigation.Titulo)
            .Select(ma => new MusicHub.ViewModels.MusicaPainelViewModel
            {
                IdMusica = ma.IdMusica,
                Titulo = ma.IdMusicaNavigation.Titulo,
                CapaUrl = ma.IdMusicaNavigation.CapaUrl,
                Duracao = ma.IdMusicaNavigation.DuracaoSeg,
                TemAudio = ma.IdMusicaNavigation.CaminhoAudio != null && ma.IdMusicaNavigation.CaminhoAudio != "",
                Reproducoes = ma.IdMusicaNavigation.HistoricoMusica.Count()
            })
            .ToListAsync();

        painel.Albuns = await _context.Album
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .OrderByDescending(a => a.IdAlbum)
            .Select(a => new MusicHub.ViewModels.CardViewModel
            {
                Id = a.IdAlbum,
                Titulo = a.Titulo,
                CapaUrl = a.CapaUrl,
                Subtitulo = a.AlbumMusica.Count() == 1 ? "1 música" : a.AlbumMusica.Count() + " músicas",
                Url = "/Album/Detalhes/" + a.IdAlbum
            })
            .ToListAsync();

        return View(painel);
    }

    // ---------------------------------------------------------------
    // VÍNCULO USUÁRIO ↔ ARTISTA (só o admin define)
    // Devolve o id do usuário (ou null se o e-mail veio vazio) e a mensagem de erro, se houver.
    // ---------------------------------------------------------------
    private async Task<(int? IdUsuario, string? Erro)> ResolverUsuarioAsync(string? email, int idArtistaAtual)
    {
        email = email?.Trim();
        if (string.IsNullOrEmpty(email)) return (null, null);

        var usuario = await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email && !u.Excluido);

        if (usuario is null) return (null, "Não existe usuário com esse e-mail.");

        if (email.EndsWith("@musichub.com", StringComparison.OrdinalIgnoreCase))
            return (null, "Contas de administrador (@musichub.com) não podem ser ligadas a um artista.");

        bool jaLigado = await _context.Artista
            .AnyAsync(a => a.IdUsuario == usuario.IdUsuario && a.IdArtista != idArtistaAtual && !a.Excluido);

        if (jaLigado) return (null, "Esse usuário já gerencia outro artista.");

        return (usuario.IdUsuario, null);
    }

    // ---------------------------------------------------------------
    // LISTAR
    // ---------------------------------------------------------------
    [Authorize(Roles = SoAdmin)]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var artistas = await _context.Artista
            .AsNoTracking()
            .OrderBy(a => a.NomeArtistico)
            .ToListAsync();

        return View(artistas);
    }

    // ---------------------------------------------------------------
    // CADASTRAR
    // ---------------------------------------------------------------
    [Authorize(Roles = SoAdmin)]
    [HttpGet]
    public IActionResult Cadastrar() => View(new MusicHub.ViewModels.CadastrarArtistaViewModel());

    [Authorize(Roles = SoAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(MusicHub.ViewModels.CadastrarArtistaViewModel model)
    {
        var caeipi = model.Caeipi?.Trim();

        if (!string.IsNullOrEmpty(caeipi) && await _context.Artista.AnyAsync(a => a.Caeipi == caeipi))
            ModelState.AddModelError(nameof(model.Caeipi), "Já existe um artista com este C.A.E.I.P.I.");

        ValidarBanner(model.Banner, nameof(model.Banner));
        ValidarBanner(model.Foto, nameof(model.Foto));

        var (idUsuario, erroUsuario) = await ResolverUsuarioAsync(model.EmailUsuario, 0);
        if (erroUsuario != null) ModelState.AddModelError(nameof(model.EmailUsuario), erroUsuario);

        if (!ModelState.IsValid) return View(model);

        var novo = new Artista
        {
            IdUsuario = idUsuario,
            CaminhoBanner = await SalvarImagemAsync(model.Banner, null, PastaBanners),
            CaminhoFoto = await SalvarImagemAsync(model.Foto, null, PastaFotos),
            // coluna UNIQUE: o SQL Server só aceita um NULL, então cada artista recebe um código próprio
            CodVerifEmail = await GerarCodigoUnicoAsync(),
            NomeArtistico = model.NomeArtistico.Trim(),
            Caeipi = caeipi,
            DataNasc = model.DataNasc,
            Biografia = model.Biografia?.Trim()
        };
        _context.Artista.Add(novo);
        await _context.SaveChangesAsync();


        TempData["Sucesso"] = "Artista cadastrado!";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // EDITAR
    // ---------------------------------------------------------------
    [Authorize(Roles = AdminOuArtista)]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        if (!User.PodeGerenciarArtista(id)) return Forbid();

        var artista = await _context.Artista.AsNoTracking().FirstOrDefaultAsync(a => a.IdArtista == id);
        if (artista is null) return NotFound();

        string? emailUsuario = artista.IdUsuario is null ? null
            : await _context.Usuario.Where(u => u.IdUsuario == artista.IdUsuario).Select(u => u.Email).FirstOrDefaultAsync();

        return View(new MusicHub.ViewModels.EditarArtistaViewModel
        {
            IdArtista = artista.IdArtista,
            NomeArtistico = artista.NomeArtistico,
            Caeipi = artista.Caeipi,
            DataNasc = artista.DataNasc,
            Biografia = artista.Biografia,
            CodVerifEmail = artista.CodVerifEmail,
            EmailVerif = artista.EmailVerif,
            Excluido = artista.Excluido,
            EmailUsuario = emailUsuario,
            BannerAtual = artista.CaminhoBanner,
            FotoAtual = artista.CaminhoFoto
        });
    }

    [Authorize(Roles = AdminOuArtista)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(MusicHub.ViewModels.EditarArtistaViewModel model)
    {
        if (!User.PodeGerenciarArtista(model.IdArtista)) return Forbid();

        var caeipi = model.Caeipi?.Trim();

        if (!string.IsNullOrEmpty(caeipi)
            && await _context.Artista.AnyAsync(a => a.Caeipi == caeipi && a.IdArtista != model.IdArtista))
            ModelState.AddModelError(nameof(model.Caeipi), "Já existe um artista com este C.A.E.I.P.I.");

        ValidarBanner(model.Banner, nameof(model.Banner));
        ValidarBanner(model.Foto, nameof(model.Foto));

        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == model.IdArtista);
        if (artista is null) return NotFound();

        // só o admin troca o usuário ligado ao artista
        int? idUsuario = artista.IdUsuario;
        if (User.EhAdmin())
        {
            var resultado = await ResolverUsuarioAsync(model.EmailUsuario, artista.IdArtista);
            if (resultado.Erro != null) ModelState.AddModelError(nameof(model.EmailUsuario), resultado.Erro);
            idUsuario = resultado.IdUsuario;
        }

        if (!ModelState.IsValid)
        {
            model.BannerAtual = artista.CaminhoBanner;
            model.FotoAtual = artista.CaminhoFoto;
            return View(model);
        }

        artista.IdUsuario = idUsuario;

        var novoBanner = await SalvarImagemAsync(model.Banner, artista.CaminhoBanner, PastaBanners);
        if (novoBanner is not null) artista.CaminhoBanner = novoBanner;

        var novaFoto = await SalvarImagemAsync(model.Foto, artista.CaminhoFoto, PastaFotos);
        if (novaFoto is not null) artista.CaminhoFoto = novaFoto;

        artista.NomeArtistico = model.NomeArtistico.Trim();
        artista.Caeipi = caeipi;
        artista.DataNasc = model.DataNasc;
        artista.Biografia = model.Biografia?.Trim();
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista atualizado!";

        // admin volta para a lista; o artista, para o próprio painel
        return User.EhAdmin() ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Painel));
    }

    // ---------------------------------------------------------------
    // EXCLUIR (marca como excluído, não apaga do banco)
    // ---------------------------------------------------------------
    [Authorize(Roles = SoAdmin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id);
        if (artista is null)
        {
            TempData["Erro"] = "Artista não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        artista.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista excluído.";
        return RedirectToAction(nameof(Index));
    }
}
}

   