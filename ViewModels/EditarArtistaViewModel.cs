
using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels
{
    public class EditarArtistaViewModel
    {
        // Foto opcional durante a edição.
        public IFormFile? Foto { get; set; }


        public string? CaminhoFoto { get; set; }

        [Required(ErrorMessage = "O ID do artista é obrigatório.")]
        public int IdArtista { get; set; }

        [Required(ErrorMessage = "O campo C.A.E.P.I é obrigatório.")]
        public string? Caeipi { get; set; }

        [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
        public string NomeArtistico { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime? DataNasc { get; set; }


        public string? Biografia { get; set; }

    }
}
