  using System.ComponentModel.DataAnnotations;
using MusicHub.Models;

namespace MusicHub.ViewModels
{
    public class CadastrarArtistaViewModel
    {

      [Required(ErrorMessage = "O campo Foto é obrigatório.")]
      public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
    public int IdArtista { get; set; }
    
    [Required(ErrorMessage = "O campo Nome Caeipi é obrigatório.")]
    public string? Caeipi { get; set; }

    [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
    public string NomeArtistico { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateTime? DataNasc { get; set; }

    [Required(ErrorMessage = "O campo Código de Verificação de Email é obrigatório.")]
    public string? CodVerifEmail { get; set; }

    [Required(ErrorMessage = "O campo Email Verificado é obrigatório.")]
    public bool EmailVerif { get; set; }

    [Required(ErrorMessage = "O campo Biografia é obrigatório.")]
    public string? Biografia { get; set; }

    [Required(ErrorMessage = "O campo Excluído é obrigatório.")]
    public bool Excluido { get; set; }

    }
}