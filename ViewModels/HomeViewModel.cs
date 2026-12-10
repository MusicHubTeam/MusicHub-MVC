namespace MusicHub.ViewModels;

public class HomeViewModel
{
    public List<CardViewModel> Recentes { get; set; } = new();

    public List<CardViewModel> Playlists { get; set; } = new();

    public List<CardViewModel> Curtidas { get; set; } = new();
}

public class CardViewModel
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string? CapaUrl { get; set; }
}
