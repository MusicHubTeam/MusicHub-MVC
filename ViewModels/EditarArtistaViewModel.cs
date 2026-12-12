  using System.ComponentModel.DataAnnotations;
using MusicHub.Models;

namespace MusicHub.ViewModels
{
    public class EditarArtistaViewModel
    {
    
    public int IdArtista { get; set; }
    
    [Required(ErrorMessage = "O campo Nome Caeipi é obrigatório.")]
    public string? Caeipi { get; set; }

    [Required(ErrorMessage = "O campo Nome Artístico é obrigatório.")]
    public string NomeArtistico { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateTime? DataNasc { get; set; }

    public string? CodVerifEmail { get; set; }

    public bool EmailVerif { get; set; }

    [Required(ErrorMessage = "O campo Biografia é obrigatório.")]
    public string? Biografia { get; set; }

    public bool Excluido { get; set; }

    // só o admin altera: usuário que gerencia o artista (vazio = ninguém)
    [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
    [Display(Name = "E-mail do usuário (opcional)")]
    public string? EmailUsuario { get; set; }

    [Display(Name = "Novo banner (opcional)")]
    public IFormFile? Banner { get; set; }

    [Display(Name = "Nova foto (opcional)")]
    public IFormFile? Foto { get; set; }

    public string? FotoAtual { get; set; }

    // só leitura: banner que já existe
    public string? BannerAtual { get; set; }

    }
}