using System.Security.Claims;

namespace MusicHub.Controllers;

// Quem pode o quê. O login grava o papel "Artista" e a claim "IdArtista" para quem gerencia um artista.
public static class PermissoesExtensions
{
    public static bool EhAdmin(this ClaimsPrincipal usuario) =>
        usuario.IsInRole("Admin") || usuario.IsInRole("Administrador");

    // id do artista que este usuário gerencia (null se não gerencia nenhum)
    public static int? IdArtista(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue("IdArtista"), out var id) ? id : null;

    public static bool EhArtista(this ClaimsPrincipal usuario) => usuario.IdArtista() != null;

    // admin gerencia todos; artista só o próprio
    public static bool PodeGerenciarArtista(this ClaimsPrincipal usuario, int idArtista) =>
        usuario.EhAdmin() || usuario.IdArtista() == idArtista;
}
