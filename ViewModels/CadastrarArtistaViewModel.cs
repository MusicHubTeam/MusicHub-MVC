using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels
{
    public class CadastrarArtistaViewModel
    {
        public int IdArtista { get; set; }

        [Display(Name = "Foto")]
        public IFormFile? Foto { get; set; }

        [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
        [Display(Name = "Nome Artístico")]
        public string NomeArtistico { get; set; } = null!;

        [Required(ErrorMessage = "O campo C.A.E.I.P.I é obrigatório.")]
        [Display(Name = "C.A.E.I.P.I")]
        public string? Caeipi { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        public DateTime? DataNasc { get; set; }

        [Required(ErrorMessage = "O campo Biografia é obrigatório.")]
        [StringLength(500, ErrorMessage = "A biografia deve ter no máximo 500 caracteres.")]
        public string? Biografia { get; set; }
    }
}