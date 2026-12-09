using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

/// <summary>
/// Local escolhido pelo usuário na tela Perfil/Localizacao.
/// Os campos de endereço são preenchidos pelo JavaScript (busca + mapa)
/// e enviados em inputs ocultos.
/// </summary>
public class LocalizacaoViewModel
{
    [Display(Name = "Endereço")]
    [Required(ErrorMessage = "Busque e selecione um local antes de salvar.")]
    [StringLength(200)]
    public string Endereco { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Bairro { get; set; }

    [StringLength(100)]
    public string? Cidade { get; set; }

    [StringLength(60)]
    public string? Estado { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "CEP inválido.")]
    public string? Cep { get; set; }

    [StringLength(60)]
    public string? Pais { get; set; }

    // Latitude/longitude ficam como texto com ponto decimal ("-23.5613") para não
    // depender da cultura do servidor (em pt-BR o "." seria lido como milhar).
    [RegularExpression(@"^-?\d{1,2}(\.\d+)?$", ErrorMessage = "Latitude inválida.")]
    public string? Latitude { get; set; }

    [RegularExpression(@"^-?\d{1,3}(\.\d+)?$", ErrorMessage = "Longitude inválida.")]
    public string? Longitude { get; set; }

    /// <summary>"Bela Vista • São Paulo, SP • 01310-100"</summary>
    public string Detalhes
    {
        get
        {
            var cidadeEstado = string.Join(", ", new[] { Cidade, Estado }.Where(s => !string.IsNullOrWhiteSpace(s)));
            var partes = new[] { Bairro, cidadeEstado, Cep }.Where(s => !string.IsNullOrWhiteSpace(s));
            return string.Join(" • ", partes);
        }
    }

    public bool TemLocal => !string.IsNullOrWhiteSpace(Endereco);
}
