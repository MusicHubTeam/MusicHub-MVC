
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// [Authorize(Roles = "Administrador,Aluno")]
public class MusicaController : Controller
{
    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] ExtensoesPermitidas =
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public MusicaController(
        MusicHubContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // ---------------------------------------------------------------
    // CARREGAR GÊNEROS
    // ---------------------------------------------------------------

    private async Task CarregarGeneros()
    {
        ViewBag.Generos = await _context.Genero
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    // ---------------------------------------------------------------
    // LISTAGEM + BUSCA
    // ---------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, int? genero)
    {
        var query = _context.Musica
            .Include(m => m.IdGeneroNavigation)
            .Include(m => m.MusicaArtista)
                .ThenInclude(ma => ma.IdArtistaNavigation)
            .Where(m => m.Excluido != true)
            .AsQueryable();

        // Busca por título ou nome artístico
        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(m =>
                m.Titulo.Contains(busca) ||
                m.MusicaArtista.Any(ma =>
                    ma.IdArtistaNavigation.NomeArtistico.Contains(busca)
                )
            );
        }

        // Filtro por gênero
        if (genero is > 0)
        {
            query = query.Where(m => m.IdGenero == genero);
        }

        var musicas = await query
            .OrderBy(m => m.Titulo)
            .ToListAsync();

        // lista de gêneros do banco + o que foi escolhido na busca
        await CarregarGeneros();
        ViewBag.Busca = busca;
        ViewBag.Genero = genero;

        return View(musicas);
    }

    // ---------------------------------------------------------------
    // ADICIONAR - GET
    // ---------------------------------------------------------------

    [HttpGet("AdicionarMusica")]
    public async Task<IActionResult> Adicionar()
    {
        await CarregarGeneros();
        return View();
    }

    // ---------------------------------------------------------------
    // ADICIONAR - POST
    // ---------------------------------------------------------------

    // [Authorize(Roles = "Administrador")]
    [HttpPost("AdicionarMusica")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(AdicionarMusicaViewModel model)
    {
        ModelState.Remove(nameof(model.IdMusica));

        if (!ModelState.IsValid || model.IdGenero == 0)
        {
            if (model.IdGenero == 0)
            {
                ModelState.AddModelError(
                    nameof(model.IdGenero),
                    "Selecione um gênero."
                );
            }

            await CarregarGeneros();
            return View(model);
        }

        bool tituloExiste = await _context.Musica
            .AnyAsync(m => m.Titulo == model.Titulo);

        if (tituloExiste)
        {
            ModelState.AddModelError(
                nameof(model.Titulo),
                "Já existe uma música com esse título."
            );

            await CarregarGeneros();
            return View(model);
        }

        bool generoExiste = await _context.Genero
            .AnyAsync(g => g.IdGenero == model.IdGenero);

        if (!generoExiste)
        {
            ModelState.AddModelError(
                nameof(model.IdGenero),
                "O gênero selecionado não existe."
            );

            await CarregarGeneros();
            return View(model);
        }

        // Validar arquivo da capa
        if (model.CapaUrl == null || model.CapaUrl.Length == 0)
        {
            ModelState.AddModelError(
                nameof(model.CapaUrl),
                "Selecione uma imagem para a capa."
            );

            await CarregarGeneros();
            return View(model);
        }

        var extensao = Path.GetExtension(model.CapaUrl.FileName).ToLowerInvariant();

        if (!ExtensoesPermitidas.Contains(extensao))
        {
            ModelState.AddModelError(
                nameof(model.CapaUrl),
                "Use um arquivo .png, .jpg, .jpeg ou .webp."
            );

            await CarregarGeneros();
            return View(model);
        }

        // Salvar imagem em wwwroot/imgs/capas
        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "capas"
        );

        Directory.CreateDirectory(pasta);

        var nomeArquivo = Guid.NewGuid() + extensao;
        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.CapaUrl.CopyToAsync(stream);
        }

        var novaMusica = new Musica
        {
            Titulo = model.Titulo,
            IdGenero = model.IdGenero,
            CapaUrl = "/imgs/capas/" + nomeArquivo,
            DataLancamento = model.DataLancamento,
            DuracaoSeg = model.DuracaoSeg,
            Excluido = false
        };

        _context.Musica.Add(novaMusica);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música cadastrada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // EDITAR - GET
    // ---------------------------------------------------------------

    // [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int IdMusica)
    {
        var musica = await _context.Musica
            .FirstOrDefaultAsync(m =>
                m.IdMusica == IdMusica &&
                m.Excluido != true
            );

        if (musica == null)
        {
            return NotFound();
        }

        var model = new EditarMusicaViewModel
        {
            IdMusica = musica.IdMusica,
            Titulo = musica.Titulo,
            IdGenero = musica.IdGenero,
            CapaUrl = musica.CapaUrl ?? string.Empty,
            DataLancamento = musica.DataLancamento ?? default,
            DuracaoSeg = musica.DuracaoSeg ?? default,
            Letra = string.Empty
        };

        await CarregarGeneros();

        return View(model);
    }

    // ---------------------------------------------------------------
    // EDITAR - POST
    // ---------------------------------------------------------------

    // [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarMusicaViewModel model)
    {
        if (!ModelState.IsValid || model.IdGenero == 0)
        {
            if (model.IdGenero == 0)
            {
                ModelState.AddModelError(
                    nameof(model.IdGenero),
                    "Selecione um gênero."
                );
            }

            await CarregarGeneros();
            return View(model);
        }

        var musica = await _context.Musica
            .FirstOrDefaultAsync(m =>
                m.IdMusica == model.IdMusica &&
                m.Excluido != true
            );

        if (musica == null)
        {
            return NotFound();
        }

        bool tituloExiste = await _context.Musica
            .AnyAsync(m =>
                m.Titulo == model.Titulo &&
                m.IdMusica != model.IdMusica
            );

        if (tituloExiste)
        {
            ModelState.AddModelError(
                nameof(model.Titulo),
                "Já existe uma música com esse título."
            );

            await CarregarGeneros();
            return View(model);
        }

        bool generoExiste = await _context.Genero
            .AnyAsync(g => g.IdGenero == model.IdGenero);

        if (!generoExiste)
        {
            ModelState.AddModelError(
                nameof(model.IdGenero),
                "O gênero selecionado não existe."
            );

            await CarregarGeneros();
            return View(model);
        }

        // Atualizar informações da música
        // A capa atual é mantida
        musica.Titulo = model.Titulo;
        musica.IdGenero = model.IdGenero;
        musica.DataLancamento = model.DataLancamento;
        musica.DuracaoSeg = model.DuracaoSeg;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música editada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // EXCLUIR - EXCLUSÃO LÓGICA
    // ---------------------------------------------------------------

    // [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int IdMusica)
    {
        var musica = await _context.Musica
            .FirstOrDefaultAsync(m => m.IdMusica == IdMusica);

        if (musica == null)
        {
            return NotFound();
        }

        if (musica.Excluido == true)
        {
            return RedirectToAction(nameof(Index));
        }

        musica.Excluido = true;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }
}
