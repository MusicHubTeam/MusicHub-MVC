using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Status
{
    public int IdStatus { get; set; }

    public string Descricao { get; set; } = null!;

    public virtual ICollection<HistoricoReproducao> HistoricoReproducao { get; set; } = new List<HistoricoReproducao>();
}
