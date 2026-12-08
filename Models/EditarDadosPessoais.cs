using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

public class EditarDadosPessoaisViewModel
{
    [Required(ErrorMessage = "Informe o nome.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o sobrenome.")]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [DataType(DataType.Date)]
    public DateTime? DataNasc { get; set; }

    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    public string? NovaSenha { get; set; }

    [DataType(DataType.Password)]
    [Compare("NovaSenha", ErrorMessage = "As senhas não conferem.")]
    public string? ConfirmarNovaSenha { get; set; }
}