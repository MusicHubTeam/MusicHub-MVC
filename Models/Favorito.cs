using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Favorito
{
    public int IdFav { get; set; }

    public int IdOuvinte { get; set; }

    public int IdMusica { get; set; }

    public string? CapaUrl { get; set; }

    public DateTime DataCurtida { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
