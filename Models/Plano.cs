using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Plano
{
    public int IdPlano { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public decimal Preco { get; set; }

    public bool SemAnuncios { get; set; }

    public bool ModoOffline { get; set; }

    public string? CaminhoImagem { get; set; }

    public virtual ICollection<Assinatura> Assinatura { get; set; } = new List<Assinatura>();
}
