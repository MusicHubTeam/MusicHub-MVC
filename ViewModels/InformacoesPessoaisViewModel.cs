using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;


public class InformacoesPessoaisViewModel
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(50, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Sobrenome")]
    [StringLength(49, ErrorMessage = "O sobrenome pode ter no máximo {1} caracteres.")]
    public string? Sobrenome { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    [StringLength(72, MinimumLength = 8, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres.")]
    public string? Senha { get; set; }


    [PaisValido(ErrorMessage = "País do telefone inválido.")]
    public string PaisTelefone { get; set; } = "BR";

    [Display(Name = "Telefone")]
    [StringLength(15, ErrorMessage = "Telefone muito longo.")]
    [RegularExpression(@"^[\d\s()\-\.]*$", ErrorMessage = "Use apenas números no telefone.")]
    public string? Telefone { get; set; }

    [Display(Name = "Data de Nascimento")]
    [DataType(DataType.Date)]
    [DataNascimentoValida]
    public DateTime? DataNascimento { get; set; }
}

public class DataNascimentoValidaAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is DateTime data)
        {
            if (data > DateTime.Today)
                return new ValidationResult("Data de nascimento inválida.");

            if (data < DateTime.Today.AddYears(-120))
                return new ValidationResult("Data de nascimento inválida.");

            return ValidationResult.Success;
        }

        return new ValidationResult("Data de nascimento inválida.");
    }
}
