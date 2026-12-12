using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels
{
    public class CadastrarArtistaViewModel
    {
        public int IdArtista { get; set; }

        [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
        [Display(Name = "E-mail do usuário (opcional)")]
        public string? EmailUsuario { get; set; }

        [Display(Name = "Foto do artista")]
        public IFormFile? Foto { get; set; }

        [Display(Name = "Banner do perfil")]
        public IFormFile? Banner { get; set; }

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