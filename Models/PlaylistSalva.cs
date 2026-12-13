namespace MusicHub.Models;

// Playlist de outra pessoa que o ouvinte guardou na biblioteca dele
public class PlaylistSalva
{
    public int IdPlaylist { get; set; }

    public int IdOuvinte { get; set; }

    public DateTime SalvaEm { get; set; } = DateTime.Now;
}
