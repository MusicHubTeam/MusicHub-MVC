using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicHub.ViewModels
{
    public class CadastrarUsuarioViewModel
    {
        public IFormFile? Foto { get; set; }

        [Required(ErrorMessage = "Informe o nome de usuário.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = null!;

        [StringLength(20)]
        public string? Celular { get; set; }

        public DateOnly? DataNascimento { get; set; }

        [StringLength(100, ErrorMessage = "O país de origem deve ter no máximo 100 caracteres.")]
        public string? PaisOrigem { get; set; }

        [Required(ErrorMessage = "Informe uma senha.")]
        [MinLength(8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = null!;

        [Required(ErrorMessage = "Confirme sua senha.")]
        [Compare("Senha", ErrorMessage = "As senhas não conferem.")]
        [DataType(DataType.Password)]
        public string ConfirmarSenha { get; set; } = null!;
    }
}
