using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Letra
{
    public int IdLetra { get; set; }

    public int IdMusica { get; set; }

    public string? TextoLetra { get; set; }

    public string? Idioma { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
