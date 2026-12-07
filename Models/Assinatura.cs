using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Assinatura
{
    public int IdAssinatura { get; set; }

    public int IdUsuario { get; set; }

    public int IdPlano { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime? DataFinal { get; set; }

    public DateTime? Status { get; set; }

    public virtual Plano IdPlanoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
    public object Plano { get; internal set; }
}
