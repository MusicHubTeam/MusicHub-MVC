namespace MusicHub.ViewModels;

public class TocandoViewModel
{
    public int IdMusica { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string? CapaUrl { get; set; }

    public string Genero { get; set; } = string.Empty;

    public DateTime? DataLancamento { get; set; }

    public TimeOnly? Duracao { get; set; }

    public List<ArtistaTocandoViewModel> Artistas { get; set; } = new();

    public string? Letra { get; set; }

    public string? Idioma { get; set; }
}

public class ArtistaTocandoViewModel
{
    public int IdArtista { get; set; }
    public string Nome { get; set; } = string.Empty;
}
