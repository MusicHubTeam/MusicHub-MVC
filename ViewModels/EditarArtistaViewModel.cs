using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels
{
    public class EditarArtistaViewModel
    {
        // Foto opcional na edição
        public IFormFile? Foto { get; set; }

        public int IdArtista { get; set; }

        [Required(ErrorMessage = "O campo Nome Caeipi é obrigatório.")]
        public string? Caeipi { get; set; }

        [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
        public string NomeArtistico { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime? DataNasc { get; set; }

        [Required(ErrorMessage = "O campo Código de Verificação de Email é obrigatório.")]
        public string? CodVerifEmail { get; set; }

        public bool EmailVerif { get; set; }

        [Required(ErrorMessage = "O campo Biografia é obrigatório.")]
        public string? Biografia { get; set; }

        public bool Excluido { get; set; }
    }
}