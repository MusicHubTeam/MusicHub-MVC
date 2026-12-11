namespace MusicHub.ViewModels;

public class BuscaViewModel
{
    public string Termo { get; set; } = string.Empty;
    public List<CardViewModel> Musicas { get; set; } = new();
    public List<CardViewModel> Artistas { get; set; } = new();
    public List<CardViewModel> Albuns { get; set; } = new();
    public List<CardViewModel> Playlists { get; set; } = new();
}
