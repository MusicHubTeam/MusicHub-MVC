namespace MusicHub.ViewModels;

public class ArtistaPerfilViewModel
{
    public int IdArtista { get; set; }

    public IFormFile? Foto { get; set; }

    public string? CaminhoFoto { get; set; }



    public string NomeArtistico { get; set; } = string.Empty;
    public string? Biografia { get; set; }
    public int TotalSeguidores { get; set; }
    public int TotalReproducoes { get; set; }
    public bool Seguindo { get; set; }
    public MusicaPerfilArtistaViewModel? UltimoLancamento { get; set; }
    public List<MusicaPerfilArtistaViewModel> MusicasPopulares { get; set; } = new();
}

public class MusicaPerfilArtistaViewModel
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? CapaUrl { get; set; }
    public DateTime? DataLancamento { get; set; }
    public int Reproducoes { get; set; }
}
