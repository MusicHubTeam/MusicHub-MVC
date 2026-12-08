namespace MusicHub.Models;

public partial class ArtistaSeguidor
{
    public int IdArtista { get; set; }
    public int IdOuvinte { get; set; }
    public DateTime SeguidoEm { get; set; } = DateTime.Now;

    public virtual Artista IdArtistaNavigation { get; set; } = null!;
    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
