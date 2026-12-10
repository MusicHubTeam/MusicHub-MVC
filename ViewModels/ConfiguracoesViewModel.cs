namespace MusicHub.ViewModels;

public class ConfiguracoesViewModel
{
    public PerfilMenuViewModel Menu { get; set; } = new();
    public int AjusteGrave { get; set; } = 50;
    public bool Notificacoes { get; set; } = true;
    public bool SincronizacaoNuvem { get; set; } = true;
}
