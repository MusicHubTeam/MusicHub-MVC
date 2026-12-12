using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string? Caeipi { get; set; }

    public string NomeArtistico { get; set; } = null!;

    public DateTime? DataNasc { get; set; }

    public string? CodVerifEmail { get; set; }

    public bool EmailVerif { get; set; }

    public string? Biografia { get; set; }

    public bool Excluido { get; set; }

    public int Seguidor { get; set; }

    public int Visualicao { get; set; }

    // caminho do banner do perfil (ex.: /imgs/banners-artistas/xxx.jpg)
    public string? CaminhoBanner { get; set; }

    // foto redonda do artista (home e busca), ex.: /imgs/fotos-artistas/xxx.jpg
    public string? CaminhoFoto { get; set; }

    // usuário que gerencia este artista (login com papel "Artista"); null = ninguém
    public int? IdUsuario { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<MusicaArtista> MusicaArtista { get; set; } = new List<MusicaArtista>();
}
