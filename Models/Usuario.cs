using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public string? PaisOrigem { get; set; }

    public string? CaminhoFotoPerfil { get; set; }

    public bool Excluido { get; set; }

    public string Senha { get; set; } = null!;

    public string? Nif { get; set; } // NULL para usuários comuns; 9 dígitos sequenciais para Admins

    public virtual ICollection<Assinatura> Assinatura { get; set; } = new List<Assinatura>();

    public virtual ICollection<HistoricoReproducao> HistoricoReproducao { get; set; } = new List<HistoricoReproducao>();

    public virtual Ouvinte? Ouvinte { get; set; }
}
