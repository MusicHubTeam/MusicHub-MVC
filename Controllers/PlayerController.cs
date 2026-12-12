using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

namespace MusicHub.Controllers;

// Endpoints do player global (wwwroot/js/player.js)
[Authorize]
public class PlayerController : Controller
{
    // máximo de músicas na fila quando não vem de uma lista (playlist, álbum...)
    private const int LimiteFilaPadrao = 50;

    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _environment;

    public PlayerController(MusicHubContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private int UsuarioLogadoId()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
        return id;
    }

    public record ArtistaDto(int Id, string Nome);

    public record FaixaDto(int Id, string Titulo, string? Capa, string Audio, int Duracao, List<ArtistaDto> Artistas);

    public record ReproducaoRequest(int IdMusica);

    // ---------------------------------------------------------------
    // FILA
    // GET /player/fila?id=5&origem=playlist&oid=12
    // origem: playlist | album | curtidas | artista | recentes | (vazio = música + parecidas)
    // ---------------------------------------------------------------

    [HttpGet("player/fila")]
    public async Task<IActionResult> Fila(int id, string? origem, int? oid)
    {
        var ids = await IdsDaOrigemAsync(origem, oid);

        // origem vazia, inválida, ou a música não faz parte dela: toca a música e outras parecidas
        if (!ids.Contains(id))
            ids = await FilaPadraoAsync(id);

        var faixas = await CarregarFaixasAsync(ids);

        var indice = faixas.FindIndex(f => f.Id == id);
        if (indice < 0)
            return Json(new { erro = "Essa música ainda não tem áudio." });

        return Json(new { faixas, indice });
    }

    private async Task<List<int>> IdsDaOrigemAsync(string? origem, int? oid)
    {
        switch (origem)
        {
            case "playlist" when oid is > 0:
            {
                var playlist = await _context.Playlist
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.IdPlaylist == oid && !p.Excluido);

                // só o dono ou, se for pública, qualquer um
                if (playlist is null || (!playlist.Publica && playlist.IdOuvinte != UsuarioLogadoId()))
                    return new List<int>();

                return await _context.PlaylistMusica
                    .Where(pm => pm.IdPlaylist == oid)
                    .OrderBy(pm => pm.OrdemFaixa).ThenBy(pm => pm.DataAdicao)
                    .Select(pm => pm.IdMusica)
                    .ToListAsync();
            }

            case "album" when oid is > 0:
                return await _context.AlbumMusica
                    .Where(am => am.IdAlbum == oid && !am.IdAlbumNavigation.Excluido)
                    .OrderBy(am => am.OrdemFaixa)
                    .Select(am => am.IdMusica)
                    .ToListAsync();

            case "curtidas":
            {
                int idUsuario = UsuarioLogadoId();
                return await _context.Favorito
                    .Where(f => f.IdOuvinte == idUsuario)
                    .OrderByDescending(f => f.DataCurtida)
                    .Select(f => f.IdMusica)
                    .ToListAsync();
            }

            case "recentes":
                return await _context.Musica
                    .OuvidasPor(UsuarioLogadoId())
                    .Select(m => m.IdMusica)
                    .Take(50)
                    .ToListAsync();

            case "artista" when oid is > 0:
                return await _context.MusicaArtista
                    .Where(ma => ma.IdArtista == oid && !ma.IdMusicaNavigation.Excluido)
                    .OrderByDescending(ma => ma.IdMusicaNavigation.HistoricoMusica.Count())
                    .ThenBy(ma => ma.IdMusicaNavigation.Titulo)
                    .Select(ma => ma.IdMusica)
                    .ToListAsync();

            default:
                return new List<int>();
        }
    }

    // a música pedida, depois as do mesmo artista, depois as mais novas do catálogo
    private async Task<List<int>> FilaPadraoAsync(int id)
    {
        var artistas = await _context.MusicaArtista
            .Where(ma => ma.IdMusica == id)
            .Select(ma => ma.IdArtista)
            .ToListAsync();

        var doArtista = await _context.Musica
            .Where(m => !m.Excluido && m.IdMusica != id && m.CaminhoAudio != null
                && m.MusicaArtista.Any(ma => artistas.Contains(ma.IdArtista)))
            .OrderBy(m => m.Titulo)
            .Select(m => m.IdMusica)
            .Take(LimiteFilaPadrao)
            .ToListAsync();

        var outras = await _context.Musica
            .Where(m => !m.Excluido && m.IdMusica != id && m.CaminhoAudio != null)
            .OrderByDescending(m => m.IdMusica)
            .Select(m => m.IdMusica)
            .Take(LimiteFilaPadrao)
            .ToListAsync();

        return new[] { id }
            .Concat(doArtista)
            .Concat(outras)
            .Distinct()
            .Take(LimiteFilaPadrao)
            .ToList();
    }

    // devolve só as músicas que têm áudio, na mesma ordem dos ids
    private async Task<List<FaixaDto>> CarregarFaixasAsync(List<int> ids)
    {
        var dados = await _context.Musica
            .AsNoTracking()
            .Where(m => ids.Contains(m.IdMusica) && !m.Excluido && m.CaminhoAudio != null && m.CaminhoAudio != "")
            .Select(m => new
            {
                m.IdMusica,
                m.Titulo,
                m.CapaUrl,
                m.CaminhoAudio,
                m.DuracaoSeg,
                Artistas = m.MusicaArtista
                    .Select(ma => new { ma.IdArtista, ma.IdArtistaNavigation.NomeArtistico })
                    .ToList()
            })
            .ToListAsync();

        return ids
            .Select(id => dados.FirstOrDefault(d => d.IdMusica == id))
            .Where(d => d != null)
            .Select(d => new FaixaDto(
                d!.IdMusica,
                d.Titulo,
                string.IsNullOrWhiteSpace(d.CapaUrl) ? null : Url.Content("~" + d.CapaUrl),
                Url.Content("~/stream/" + d.IdMusica),
                d.DuracaoSeg is null ? 0 : (int)d.DuracaoSeg.Value.ToTimeSpan().TotalSeconds,
                d.Artistas.Select(a => new ArtistaDto(a.IdArtista, a.NomeArtistico)).ToList()))
            .ToList();
    }

    // ---------------------------------------------------------------
    // CURTIR (coração do player)
    // GET  /player/curtida?id=5   -> diz se está curtida
    // POST /player/curtida        -> curte ou descurte
    // ---------------------------------------------------------------

    public class CurtidaDto
    {
        public int IdMusica { get; set; }
    }

    [HttpGet("player/curtida")]
    public async Task<IActionResult> Curtida(int id)
    {
        int idUsuario = UsuarioLogadoId();
        var curtida = await _context.Favorito.AnyAsync(f => f.IdOuvinte == idUsuario && f.IdMusica == id);
        return Json(new { curtida });
    }

    [HttpPost("player/curtida")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlternarCurtida([FromBody] CurtidaDto dto)
    {
        int idUsuario = UsuarioLogadoId();

        if (!await _context.Musica.AnyAsync(m => m.IdMusica == dto.IdMusica && !m.Excluido))
            return NotFound();

        var favoritos = await _context.Favorito
            .Where(f => f.IdOuvinte == idUsuario && f.IdMusica == dto.IdMusica)
            .ToListAsync();

        if (favoritos.Count > 0)
        {
            _context.Favorito.RemoveRange(favoritos);
            await _context.SaveChangesAsync();
            return Json(new { curtida = false });
        }

        // Favorito aponta para Ouvinte; cria a linha se o usuário ainda não tem
        if (!await _context.Ouvinte.AnyAsync(o => o.IdOuvinte == idUsuario))
        {
            _context.Ouvinte.Add(new Ouvinte { IdOuvinte = idUsuario });
            await _context.SaveChangesAsync();
        }

        _context.Favorito.Add(new Favorito { IdOuvinte = idUsuario, IdMusica = dto.IdMusica, DataCurtida = DateTime.Now });
        await _context.SaveChangesAsync();
        return Json(new { curtida = true });
    }

    // ---------------------------------------------------------------
    // ÁUDIO: GET /stream/5
    // Rota própria (e não o arquivo estático) para o navegador conseguir pular para qualquer
    // ponto da música (requisições Range) e só quem está logado ouvir.
    // ---------------------------------------------------------------

    [HttpGet("stream/{id:int}")]
    public async Task<IActionResult> Stream(int id)
    {
        var caminho = await _context.Musica
            .AsNoTracking()
            .Where(m => m.IdMusica == id && !m.Excluido)
            .Select(m => m.CaminhoAudio)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(caminho)) return NotFound();

        // o arquivo precisa estar dentro de wwwroot/audio
        var pasta = Path.GetFullPath(Path.Combine(_environment.WebRootPath, "audio")) + Path.DirectorySeparatorChar;
        var arquivo = Path.GetFullPath(Path.Combine(_environment.WebRootPath, caminho.TrimStart('/', '\\')));

        if (!arquivo.StartsWith(pasta, StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(arquivo))
            return NotFound();

        return PhysicalFile(arquivo, "audio/mpeg", enableRangeProcessing: true);
    }

    // ---------------------------------------------------------------
    // REPRODUÇÃO REGISTRADA
    // O player chama isto uma vez por música, depois de ouvir 30 s (ou metade, se for curta)
    // ---------------------------------------------------------------

    [HttpPost("player/reproduzida")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reproduzida([FromBody] ReproducaoRequest pedido)
    {
        int idUsuario = UsuarioLogadoId();
        if (idUsuario == 0) return Unauthorized();

        var musica = await _context.Musica
            .Include(m => m.MusicaArtista)
            .FirstOrDefaultAsync(m => m.IdMusica == pedido.IdMusica && !m.Excluido);

        if (musica is null) return NotFound();

        // Historico_Reproducao exige um Status; cria o padrão na primeira vez
        var status = await _context.Status.FirstOrDefaultAsync(s => s.Descricao == "Reproduzida");
        if (status is null)
        {
            status = new Status { Descricao = "Reproduzida" };
            _context.Status.Add(status);
            await _context.SaveChangesAsync();
        }

        _context.HistoricoReproducao.Add(new HistoricoReproducao
        {
            IdUsuario = idUsuario,
            IdStatus = status.IdStatus,
            ReproduzidoEm = DateTime.Now,
            Concluida = true,
            HistoricoMusica = new List<HistoricoMusica>
            {
                new() { IdMusica = musica.IdMusica, OrdemReproducao = 1 }
            }
        });

        // conta a reprodução no perfil de cada artista da música
        var idsArtistas = musica.MusicaArtista.Select(ma => ma.IdArtista).ToList();
        var artistas = await _context.Artista.Where(a => idsArtistas.Contains(a.IdArtista)).ToListAsync();
        foreach (var artista in artistas) artista.Visualicao++;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
