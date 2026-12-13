using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// Consultas e utilidades usadas pela Home, Playlist e Album
public static class ColecaoHelper
{
    // Transforma músicas em linhas de faixa (com os artistas). Mantém a ordem que a consulta já tinha.
    public static IQueryable<FaixaViewModel> ParaFaixas(this IQueryable<Musica> musicas) =>
        musicas.Select(m => new FaixaViewModel
        {
            IdMusica = m.IdMusica,
            Titulo = m.Titulo,
            CapaUrl = m.CapaUrl,
            Duracao = m.DuracaoSeg,
            Artistas = m.MusicaArtista
                .Select(ma => new ArtistaTocandoViewModel
                {
                    IdArtista = ma.IdArtista,
                    Nome = ma.IdArtistaNavigation.NomeArtistico
                })
                .ToList()
        });

    // Músicas que o usuário já ouviu, da ouvida por último para a mais antiga
    public static IQueryable<Musica> OuvidasPor(this IQueryable<Musica> musicas, int idUsuario) =>
        musicas
            .Where(m => !m.Excluido &&
                m.HistoricoMusica.Any(h => h.IdHistoricoNavigation.IdUsuario == idUsuario))
            .OrderByDescending(m => m.HistoricoMusica
                .Where(h => h.IdHistoricoNavigation.IdUsuario == idUsuario)
                .Max(h => h.IdHistoricoNavigation.ReproduzidoEm));

    // Cartões de playlist: as suas mostram a quantidade, as dos outros mostram o dono
    public static IQueryable<CardViewModel> ParaCartoes(this IQueryable<Playlist> playlists, int idUsuario) =>
        playlists.Select(p => new CardViewModel
        {
            Id = p.IdPlaylist,
            Titulo = p.Titulo,
            // sem capa própria, usa a capa da primeira música
            CapaUrl = p.CaminhoImagemCapa ?? p.PlaylistMusica
                .OrderBy(pm => pm.OrdemFaixa)
                .Select(pm => pm.IdMusicaNavigation.CapaUrl)
                .FirstOrDefault(),
            Subtitulo = p.IdOuvinte == idUsuario
                ? RotuloMusicas(p.PlaylistMusica.Count(pm => !pm.IdMusicaNavigation.Excluido))
                : "de " + p.IdOuvinteNavigation.IdOuvinteNavigation.Nome,
            Url = "/Playlist/Detalhes/" + p.IdPlaylist
        });

    // "Banda Luz, Dani"
    public static string? NomesDosArtistas(IEnumerable<ArtistaTocandoViewModel> artistas)
    {
        var nomes = artistas.Select(a => a.Nome).Distinct().ToList();
        return nomes.Count == 0 ? null : string.Join(", ", nomes);
    }

    public static string RotuloMusicas(int quantidade) =>
        quantidade == 1 ? "1 música" : $"{quantidade} músicas";

    public static string RotuloDuracao(IEnumerable<TimeOnly?> duracoes)
    {
        var total = duracoes.Where(d => d.HasValue).Sum(d => d!.Value.ToTimeSpan().TotalSeconds);
        var t = TimeSpan.FromSeconds(total);
        if (t.TotalHours >= 1) return $"{(int)t.TotalHours} h {t.Minutes} min";
        return $"{t.Minutes} min";
    }

    // mm:ss (ou h:mm:ss)
    public static string Duracao(TimeOnly? d)
    {
        if (d is null) return "--:--";
        var t = d.Value.ToTimeSpan();
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
            : $"{t.Minutes}:{t.Seconds:00}";
    }

    public static readonly string[] ExtensoesImagem = { ".jpg", ".jpeg", ".png", ".webp" };

    // valida e salva uma imagem em wwwroot/imgs/capas; devolve o caminho ou null
    public static async Task<string?> SalvarCapaAsync(IFormFile? arquivo, string webRoot)
    {
        if (arquivo is not { Length: > 0 }) return null;

        var pasta = Path.Combine(webRoot, "imgs", "capas");
        Directory.CreateDirectory(pasta);

        var nome = Guid.NewGuid() + Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        await using var stream = new FileStream(Path.Combine(pasta, nome), FileMode.Create);
        await arquivo.CopyToAsync(stream);

        return "/imgs/capas/" + nome;
    }

    // devolve a mensagem de erro, ou null se a imagem está ok (ou não foi enviada)
    public static string? ValidarImagem(IFormFile? arquivo)
    {
        if (arquivo is not { Length: > 0 }) return null;

        var ext = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        if (!ExtensoesImagem.Contains(ext) || !arquivo.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return "Use uma imagem .png, .jpg, .jpeg ou .webp.";
        if (arquivo.Length > 8 * 1024 * 1024)
            return "A imagem pode ter no máximo 8 MB.";
        return null;
    }
}
