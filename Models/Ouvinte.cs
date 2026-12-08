using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Ouvinte
{
    public int IdOuvinte { get; set; }

    public string? Celular { get; set; }

    public DateTime? DataNasc { get; set; }

    public string? CodVerifEmail { get; set; }

    public bool EmailVerif { get; set; }

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual ICollection<ArtistaSeguidor> ArtistaSeguidor { get; set; } = new List<ArtistaSeguidor>();

    public virtual Usuario IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();
}
