
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class ArtistaController : Controller
{
    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _env;

    private const string PastaFotos = "imgs/usuarios";

    private static readonly string[] ExtensoesPermitidas =
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public ArtistaController(
        MusicHubContext context,
        IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // =========================================================
    // AUXILIAR: CARREGAR GÊNEROS
    // =========================================================

    private async Task CarregarGeneros()
    {
        ViewBag.Generos = await _context.Genero
            .AsNoTracking()
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    // =========================================================
    // AUXILIAR: VALIDAR DADOS
    // =========================================================

    private async Task ValidarDadosAsync(
        string? caeipi,
        string nomeArtistico,
        string? biografia,
        DateTime? dataNascimento,
        int? idArtista = null)
    {
        if (string.IsNullOrWhiteSpace(nomeArtistico))
            return;

        if (!string.IsNullOrWhiteSpace(caeipi))
        {
            bool caeipiExiste = await _context.Artista.AnyAsync(a =>
                a.Caeipi == caeipi &&
                a.IdArtista != idArtista &&
                !a.Excluido);

            if (caeipiExiste)
                ModelState.AddModelError(
                    "Caeipi",
                    "Este C.A.E.P.I já está cadastrado.");
        }

        bool nomeExiste = await _context.Artista.AnyAsync(a =>
            a.NomeArtistico == nomeArtistico &&
            a.IdArtista != idArtista &&
            !a.Excluido);

        if (nomeExiste)
            ModelState.AddModelError(
                "NomeArtistico",
                "Este nome artístico já está cadastrado.");


        if (!string.IsNullOrWhiteSpace(biografia) &&
            biografia.Length > 500)
        {
            ModelState.AddModelError(
                "Biografia",
                "A biografia deve possuir no máximo 500 caracteres.");
        }

        if (dataNascimento.HasValue &&
            dataNascimento.Value.Date >= DateTime.Today)
        {
            ModelState.AddModelError(
                "DataNasc",
                "A data de nascimento deve ser anterior à data atual.");
        }
    }

    // =========================================================
    // AUXILIAR: VALIDAR FOTO
    // =========================================================

    private bool ValidarFoto(IFormFile? foto)
    {
        if (foto == null || foto.Length == 0)
        {
            ModelState.AddModelError(
                "Foto",
                "Selecione uma imagem para o artista.");

            return false;
        }

        string extensao = Path.GetExtension(foto.FileName)
            .ToLowerInvariant();

        if (!ExtensoesPermitidas.Contains(extensao))
        {
            ModelState.AddModelError(
                "Foto",
                "Formato inválido. Utilize JPG, JPEG, PNG ou WEBP.");

            return false;
        }

        if (foto.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "Foto",
                "A imagem deve possuir no máximo 5 MB.");

            return false;
        }

        return true;
    }

    // =========================================================
    // AUXILIAR: SALVAR FOTO
    // =========================================================

    private async Task<string> SalvarFotoAsync(IFormFile foto)
    {
        string pasta = Path.Combine(
            _env.WebRootPath,
            PastaFotos);

        Directory.CreateDirectory(pasta);

        string extensao = Path.GetExtension(foto.FileName)
            .ToLowerInvariant();

        string nomeArquivo = $"{Guid.NewGuid():N}{extensao}";

        string caminhoCompleto = Path.Combine(
            pasta,
            nomeArquivo);

        await using (var stream = new FileStream(
            caminhoCompleto,
            FileMode.Create))
        {
            await foto.CopyToAsync(stream);
        }

        return $"/{PastaFotos}/{nomeArquivo}";
    }

    // =========================================================
    // AUXILIAR: EXCLUIR FOTO ANTIGA
    // =========================================================

    private void ExcluirFotoLocal(string? caminhoFoto)
    {
        if (string.IsNullOrWhiteSpace(caminhoFoto))
            return;

        string prefixo = $"/{PastaFotos}/";

        if (!caminhoFoto.StartsWith(
            prefixo,
            StringComparison.OrdinalIgnoreCase))
            return;

        string nomeArquivo = Path.GetFileName(caminhoFoto);

        string caminhoCompleto = Path.Combine(
            _env.WebRootPath,
            PastaFotos,
            nomeArquivo);

        if (System.IO.File.Exists(caminhoCompleto))
            System.IO.File.Delete(caminhoCompleto);
    }

    // =========================================================
    // INDEX: LISTAR ARTISTAS
    // Rota: /Artista/Index
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var artistas = await _context.Artista
            .AsNoTracking()
            .Where(a => !a.Excluido)
            .OrderBy(a => a.NomeArtistico)
            .ToListAsync();

        return View(artistas);
    }

    // =========================================================
    // CADASTRAR ARTISTA
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        await CarregarGeneros();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Cadastrar(
        CadastrarArtistaViewModel vm)
    {
        await ValidarDadosAsync(
            vm.Caeipi,
            vm.NomeArtistico,
            vm.Biografia,
            vm.DataNasc);

        ValidarFoto(vm.Foto);

        if (!ModelState.IsValid)
        {
            await CarregarGeneros();
            return View(vm);
        }

        string? caminhoFoto = null;

        try
        {
            caminhoFoto = await SalvarFotoAsync(vm.Foto!);

            var artista = new Artista
            {
                Caeipi = vm.Caeipi,
                NomeArtistico = vm.NomeArtistico.Trim(),
                DataNasc = vm.DataNasc,
                Biografia = vm.Biografia,
                Excluido = false,
                CaminhoFoto = caminhoFoto
            };

            _context.Artista.Add(artista);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista cadastrado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            if (caminhoFoto != null)
                ExcluirFotoLocal(caminhoFoto);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível cadastrar o artista. Tente novamente.");

            await CarregarGeneros();
            return View(vm);
        }
    }

    // =========================================================
    // EDITAR ARTISTA
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        var vm = new EditarArtistaViewModel
        {
            IdArtista = artista.IdArtista,
            Caeipi = artista.Caeipi,
            NomeArtistico = artista.NomeArtistico,
            DataNasc = artista.DataNasc,
            Biografia = artista.Biografia,
            CaminhoFoto = artista.CaminhoFoto
        };

        await CarregarGeneros();

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Editar(
        int id,
        EditarArtistaViewModel vm)
    {
        if (id != vm.IdArtista)
            return BadRequest();

        var artista = await _context.Artista
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        await ValidarDadosAsync(
            vm.Caeipi,
            vm.NomeArtistico,
            vm.Biografia,
            vm.DataNasc,
            id);

        if (vm.Foto is { Length: > 0 })
            ValidarFoto(vm.Foto);

        if (!ModelState.IsValid)
        {
            await CarregarGeneros();
            return View(vm);
        }

        string? novaFoto = null;
        string? fotoAntiga = artista.CaminhoFoto;

        try
        {
            if (vm.Foto is { Length: > 0 })
                novaFoto = await SalvarFotoAsync(vm.Foto);

            artista.Caeipi = vm.Caeipi;
            artista.NomeArtistico = vm.NomeArtistico.Trim();
            artista.DataNasc = vm.DataNasc;
            artista.Biografia = vm.Biografia;

            if (novaFoto != null)
                artista.CaminhoFoto = novaFoto;

            await _context.SaveChangesAsync();

            if (novaFoto != null && fotoAntiga != null)
                ExcluirFotoLocal(fotoAntiga);

            TempData["Sucesso"] = "Artista atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            if (novaFoto != null)
                ExcluirFotoLocal(novaFoto);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível atualizar o artista.");

            await CarregarGeneros();
            return View(vm);
        }
    }

    // =========================================================
    // EXCLUIR ARTISTA
    // Exclusão lógica
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artista
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        artista.Excluido = true;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista excluído com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // PERFIL PÚBLICO DO ARTISTA
    // Rota: /Artista/Perfil/ID
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Perfil(int id)
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .FirstOrDefaultAsync(a =>
                a.IdArtista == id && !a.Excluido);

        if (artista == null)
            return NotFound();

        var idsMusicas = _context.MusicaArtista
            .Where(ma => ma.IdArtista == id)
            .Select(ma => ma.IdMusica);

        var totalSeguidores = await _context.ArtistaSeguidor
            .CountAsync(s => s.IdArtista == id);

        var totalReproducoes = await _context.HistoricoMusica
            .CountAsync(hm => idsMusicas.Contains(hm.IdMusica));

        var musicasPopulares = await _context.Musica
            .AsNoTracking()
            .Where(m =>
                idsMusicas.Contains(m.IdMusica) &&
                !m.Excluido)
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
            .Where(m =>
                idsMusicas.Contains(m.IdMusica) &&
                !m.Excluido)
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

        bool seguindo = false;

        if (int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var usuarioId))
        {
            seguindo = await _context.ArtistaSeguidor
                .AnyAsync(s =>
                    s.IdArtista == id &&
                    s.IdOuvinte == usuarioId);
        }

        var vm = new ArtistaPerfilViewModel
        {
            IdArtista = artista.IdArtista,
            NomeArtistico = artista.NomeArtistico,
            Biografia = artista.Biografia,
            TotalSeguidores = totalSeguidores,
            TotalReproducoes = totalReproducoes,
            Seguindo = seguindo,
            UltimoLancamento = ultimoLancamento,
            MusicasPopulares = musicasPopulares
        };

        return View(vm);
    }

    // =========================================================
    // SEGUIR ARTISTA
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seguir(int id)
    {
        var artistaExiste = await _context.Artista
            .AnyAsync(a => a.IdArtista == id && !a.Excluido);

        if (!artistaExiste)
            return NotFound();

        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var usuarioId))
        {
            return Challenge();
        }

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdOuvinte == usuarioId);

        if (ouvinte == null)
        {
            ouvinte = new Ouvinte
            {
                IdOuvinte = usuarioId
            };

            _context.Ouvinte.Add(ouvinte);
            await _context.SaveChangesAsync();
        }

        bool jaSegue = await _context.ArtistaSeguidor
            .AnyAsync(s =>
                s.IdArtista == id &&
                s.IdOuvinte == usuarioId);

        if (!jaSegue)
        {
            _context.ArtistaSeguidor.Add(new ArtistaSeguidor
            {
                IdArtista = id,
                IdOuvinte = usuarioId,
                SeguidoEm = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Você começou a seguir este artista.";
        }

        return RedirectToAction(nameof(Perfil), new { id });
    }

    // =========================================================
    // DEIXAR DE SEGUIR ARTISTA
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeixarDeSeguir(int id)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var usuarioId))
        {
            return Challenge();
        }

        var relacionamento = await _context.ArtistaSeguidor
            .FirstOrDefaultAsync(s =>
                s.IdArtista == id &&
                s.IdOuvinte == usuarioId);

        if (relacionamento != null)
        {
            _context.ArtistaSeguidor.Remove(relacionamento);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Você deixou de seguir este artista.";
        }

        return RedirectToAction(nameof(Perfil), new { id });
    }
}
