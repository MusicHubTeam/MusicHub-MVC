using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class MusicaArtista
{
    public int IdMusica { get; set; }

    public int IdArtista { get; set; }

    public string? TipoParticipacao { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
