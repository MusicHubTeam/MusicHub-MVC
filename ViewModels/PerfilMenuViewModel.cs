namespace MusicHub.ViewModels;

public class PerfilMenuViewModel
{
    public string Nome { get; set; } = "Usuário";
    public string Plano { get; set; } = "Gratuito";
    public string FotoUrl { get; set; } = "/imgs/perfil/avatar-padrao.svg";
    public string MenuAtivo { get; set; } = string.Empty;
}
