using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int IdArtista { get; set; }

    public string Titulo { get; set; } = null!;

    public string? CapaUrl { get; set; }

    public DateTime? DataLancamento { get; set; }

    public bool Excluido { get; set; }

    public virtual ICollection<AlbumMusica> AlbumMusica { get; set; } = new List<AlbumMusica>();

    public virtual Artista IdArtistaNavigation { get; set; } = null!;
}
