using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int IdGenero { get; set; }

    public string Titulo { get; set; } = null!;

    public string? CapaUrl { get; set; }

    public DateTime? DataLancamento { get; set; }

    public TimeOnly? DuracaoSeg { get; set; }

    // caminho do arquivo .mp3 (ex.: /audio/xxx.mp3)
    public string? CaminhoAudio { get; set; }

    public bool Excluido { get; set; }

    public virtual ICollection<AlbumMusica> AlbumMusica { get; set; } = new List<AlbumMusica>();

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual ICollection<HistoricoMusica> HistoricoMusica { get; set; } = new List<HistoricoMusica>();

    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    public virtual ICollection<Letra> Letra { get; set; } = new List<Letra>();

    public virtual ICollection<MusicaArtista> MusicaArtista { get; set; } = new List<MusicaArtista>();

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();

   
}
