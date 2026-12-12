namespace MusicHub.ViewModels;

public class HomeViewModel
{
    public List<CardViewModel> Recentes { get; set; } = new();

    public int? IdDestaque { get; set; }

    public List<CardViewModel> Aleatorias { get; set; } = new();

    public List<CardViewModel> Artistas { get; set; } = new();

    public List<CardViewModel> Playlists { get; set; } = new();

    public List<CardViewModel> Curtidas { get; set; } = new();

    public List<CardViewModel> Albuns { get; set; } = new();
}

public class CardViewModel
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    // linha de baixo do cartão (artista, "5 músicas"...)
    public string? Subtitulo { get; set; }

    public string? CapaUrl { get; set; }

    // para onde o cartão leva ao clicar
    public string? Url { get; set; }
}
