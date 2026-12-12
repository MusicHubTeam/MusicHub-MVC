using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class PlayingController : Controller
{
    private readonly MusicHubContext _context;

    public PlayingController(MusicHubContext context)
    {
        _context = context;
    }

    // GET /playing    -> nenhuma música tocando
    // GET /playing/5  -> toca a música 5
    [HttpGet("playing/{id:int?}")]
    public async Task<IActionResult> Index(int? id)
    {
        var model = await _context.Musica
            .AsNoTracking()
            .Where(m => m.IdMusica == id && !m.Excluido)
            .Select(m => new TocandoViewModel
            {
                IdMusica = m.IdMusica,
                Titulo = m.Titulo,
                CapaUrl = m.CapaUrl,
                Genero = m.IdGeneroNavigation.Nome,
                DataLancamento = m.DataLancamento,
                Duracao = m.DuracaoSeg,
                Artistas = m.MusicaArtista
                    .Select(ma => new ArtistaTocandoViewModel
                    {
                        IdArtista = ma.IdArtista,
                        Nome = ma.IdArtistaNavigation.NomeArtistico
                    })
                    .ToList(),
                Letra = m.Letra
                    .Select(l => l.TextoLetra)
                    .FirstOrDefault(),
                Idioma = m.Letra
                    .Select(l => l.Idioma)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync();

        // Sem ID ou música inexistente: mesma tela, vazia (IdMusica = 0)
        model ??= new TocandoViewModel { Titulo = "Nenhuma música tocando" };

        ViewData["Title"] = model.Titulo;

        return View(model);
    }
}
