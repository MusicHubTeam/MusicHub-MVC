using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MusicHub.ViewModels;

public class ContaViewModel
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Nacionalidade")]
    [PaisValido(ErrorMessage = "Escolha uma nacionalidade válida.")]
    public string PaisOrigem { get; set; } = "BR";

    [Display(Name = "Foto de perfil")]
    public IFormFile? Foto { get; set; }

    [BindNever]
    public string Plano { get; set; } = "Gratuito";

    [BindNever]
    public string FotoUrl { get; set; } = "/imgs/perfil/avatar-padrao.svg";
}

public class PaisValidoAttribute : ValidationAttribute
{
    // Lista estática gerada uma única vez com todos os países do mundo
    public static readonly List<PaisItem> ListaPaises = CarregarPaises();

    private static List<PaisItem> CarregarPaises()
    {
        var dicionario = new Dictionary<string, PaisItem>(StringComparer.OrdinalIgnoreCase);

        foreach (var cultura in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
        {
            try
            {
                var regiao = new RegionInfo(cultura.Name);
                var codigo = regiao.TwoLetterISORegionName;

                if (codigo.Length == 2 && !dicionario.ContainsKey(codigo))
                {
                    dicionario[codigo] = new PaisItem
                    {
                        Codigo = codigo,
                        Nome = regiao.DisplayName,
                        ClasseBandeira = $"fi-{codigo.ToLowerInvariant()}"
                    };
                }
            }
            catch
            {
                // Ignora culturas neutras/inválidas
            }
        }

        return dicionario.Values.OrderBy(p => p.Nome).ToList();
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string codigo && ListaPaises.Any(p => p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "Escolha uma nacionalidade válida.");
    }
}

public class PaisItem
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string ClasseBandeira { get; set; } = string.Empty;
}
