namespace MusicHub.ViewModels;

public class PainelArtistaViewModel
{
    public int IdArtista { get; set; }
    public string NomeArtistico { get; set; } = string.Empty;
    public string? CaminhoBanner { get; set; }
    public int Seguidores { get; set; }
    public int Reproducoes { get; set; }
    public List<MusicaPainelViewModel> Musicas { get; set; } = new();
    public List<CardViewModel> Albuns { get; set; } = new();
}

public class MusicaPainelViewModel
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? CapaUrl { get; set; }
    public int Reproducoes { get; set; }
    public TimeOnly? Duracao { get; set; }
    public bool TemAudio { get; set; }
}
