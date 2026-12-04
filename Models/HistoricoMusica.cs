using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class HistoricoMusica
{
    public int IdHistorico { get; set; }

    public int IdMusica { get; set; }

    public int? OrdemReproducao { get; set; }

    public virtual HistoricoReproducao IdHistoricoNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
