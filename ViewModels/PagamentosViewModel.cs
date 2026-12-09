namespace MusicHub.ViewModels;

/// <summary>
/// Dados da tela Perfil/Pagamentos (somente leitura).
/// O plano e o histórico vêm das tabelas Assinatura + Plano.
/// </summary>
public class PagamentosViewModel
{
    public string NomePlano { get; set; } = "Gratuito";
    public string? DescricaoPlano { get; set; }
    public string? ImagemPlano { get; set; }
    public decimal PrecoMensal { get; set; }
    public bool PlanoAtivo { get; set; }

    /// <summary>Próxima data de cobrança (null quando o plano é gratuito ou já tem data final).</summary>
    public DateTime? ProximaCobranca { get; set; }

    /// <summary>Data em que a assinatura termina, quando DataFinal está preenchida.</summary>
    public DateTime? DataTermino { get; set; }

    /// <summary>
    /// Cartão cadastrado. Fica null enquanto o banco não tiver uma tabela de
    /// formas de pagamento — a tela mostra o estado "nenhum cartão".
    /// </summary>
    public CartaoResumoViewModel? Cartao { get; set; }

    public List<PagamentoHistoricoViewModel> Historico { get; set; } = new();

    public bool EhGratuito => PrecoMensal <= 0;
}

public class CartaoResumoViewModel
{
    public string Bandeira { get; set; } = string.Empty;
    public string UltimosDigitos { get; set; } = string.Empty;
    public int MesValidade { get; set; }
    public int AnoValidade { get; set; }
}

public class PagamentoHistoricoViewModel
{
    public DateTime Data { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Status { get; set; } = "Pago";
}
