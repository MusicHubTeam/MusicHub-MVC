using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

// uma linha de música nas telas de playlist, curtidas e álbum
public class FaixaViewModel
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? CapaUrl { get; set; }
    public List<ArtistaTocandoViewModel> Artistas { get; set; } = new();
    public TimeOnly? Duracao { get; set; }
}

public class PlaylistDetalhesViewModel
{
    public int IdPlaylist { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? CapaUrl { get; set; }
    public bool Publica { get; set; }
    public string Dono { get; set; } = string.Empty;
    public bool EhDono { get; set; }
    public bool Salva { get; set; } // playlist de outra pessoa guardada na biblioteca
    public List<FaixaViewModel> Faixas { get; set; } = new();

    // só para o dono: músicas que ainda não estão na playlist
    public List<FaixaViewModel> Sugestoes { get; set; } = new();
    public string? Busca { get; set; }
}

public class PlaylistFormViewModel
{
    public int IdPlaylist { get; set; }

    [Required(ErrorMessage = "Dê um nome para a playlist.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Titulo { get; set; } = string.Empty;

    [Display(Name = "Playlist pública")]
    public bool Publica { get; set; } = true;

    [Display(Name = "Capa (opcional)")]
    public IFormFile? Capa { get; set; }

    public string? CapaAtual { get; set; }
}

public class CurtidasViewModel
{
    public List<FaixaViewModel> Faixas { get; set; } = new();
}

public class AlbumDetalhesViewModel
{
    public int IdAlbum { get; set; }
    public int IdArtista { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Artista { get; set; } = string.Empty;
    public string? CapaUrl { get; set; }
    public DateTime? DataLancamento { get; set; }
    public bool PodeEditar { get; set; }
    public List<FaixaViewModel> Faixas { get; set; } = new();
}

public class AlbumFormViewModel
{
    public int IdAlbum { get; set; }

    [Required(ErrorMessage = "Selecione o artista do álbum.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o artista do álbum.")]
    [Display(Name = "Artista")]
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "Dê um título para o álbum.")]
    [StringLength(50, ErrorMessage = "O título pode ter no máximo 50 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de lançamento")]
    public DateTime? DataLancamento { get; set; }

    [Display(Name = "Capa")]
    public IFormFile? Capa { get; set; }

    public string? CapaAtual { get; set; }

    // músicas marcadas, na ordem das faixas
    public List<int> Musicas { get; set; } = new();
}

// opção da lista de músicas do formulário de álbum
public class MusicaOpcaoViewModel
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public List<int> IdsArtistas { get; set; } = new();
    public string Artistas { get; set; } = string.Empty;
}
