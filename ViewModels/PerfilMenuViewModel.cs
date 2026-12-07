namespace MusicHub.ViewModels;

public class PerfilMenuViewModel
{
    public string Nome { get; set; } = "Usuário";
    public string Plano { get; set; } = "Gratuito";
    public string FotoUrl { get; set; } = "/images/avatar-padrao.png";
    public string MenuAtivo { get; set; } = string.Empty;
}
