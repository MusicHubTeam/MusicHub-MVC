using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

public class EditarContaViewModel
{
    [Required(ErrorMessage = "Informe o nome de usuário.")]
    public string NomeUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o país de origem.")]
    public string? PaisOrigem { get; set; }

    public int? IdPlanoSelecionado { get; set; }

    public string NomePlanoAtual { get; set; } = "Sem plano ativo";

    public int? IdUsuarioAlvo { get; set; }
}