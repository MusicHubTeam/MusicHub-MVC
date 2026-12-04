using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public int IdOuvinte { get; set; }

    public int? IdMusica { get; set; }

    public string Titulo { get; set; } = null!;

    public bool Publica { get; set; }

    public string? CaminhoImagemCapa { get; set; }

    public DateTime DataCriacao { get; set; }

    public bool Excluido { get; set; }

    public virtual Musica? IdMusicaNavigation { get; set; }

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();
}
