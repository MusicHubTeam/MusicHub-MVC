using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class HistoricoReproducao
{
    public int IdHistorico { get; set; }

    public int IdUsuario { get; set; }

    public int IdStatus { get; set; }

    public DateTime ReproduzidoEm { get; set; }

    public bool Concluida { get; set; }

    public virtual ICollection<HistoricoMusica> HistoricoMusica { get; set; } = new List<HistoricoMusica>();

    public virtual Status IdStatusNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
