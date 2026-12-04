using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class AlbumMusica
{
    public int IdAlbum { get; set; }

    public int IdMusica { get; set; }

    public int? OrdemFaixa { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
