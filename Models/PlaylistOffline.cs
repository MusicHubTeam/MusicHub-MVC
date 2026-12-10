using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class PlaylistOffline
{
    public int IdPlaylistOffline { get; set; }

    public int IdUsuario { get; set; }

    public int IdPlaylist { get; set; }

    public DateTime DataSalvamento { get; set; }

    public virtual Playlist IdPlaylistNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
