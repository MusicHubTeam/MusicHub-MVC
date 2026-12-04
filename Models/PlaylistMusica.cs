using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class PlaylistMusica
{
    public int IdMusica { get; set; }

    public int IdPlaylist { get; set; }

    public int? OrdemFaixa { get; set; }

    public DateOnly DataAdicao { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Playlist IdPlaylistNavigation { get; set; } = null!;
}
