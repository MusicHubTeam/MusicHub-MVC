using System.ComponentModel.DataAnnotations.Schema;

namespace MusicHub.Models;

public partial class Assinatura
{
    [NotMapped]
    public Plano Plano
    {
        get => IdPlanoNavigation;
        set => IdPlanoNavigation = value;
    }
}
