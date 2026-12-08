using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class PerfilController : Controller
{
    private const long TamanhoMaximoFoto = 5 * 1024 * 1024; // 5 MB
    private const string PastaFotos = "uploads/perfil";
    private const string FotoPadrao = "/images/perfil-padrao.png";
    private static readonly string[] ExtensoesFoto = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly MusicHubContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<PerfilController> _logger;

    public PerfilController(MusicHubContext context, IWebHostEnvironment env, ILogger<PerfilController> logger)
    {
        _context = context;
        _env = env;
        _logger = logger;
    }

    // ------------------------------------------------------------------
    // GET /Perfil -> abre a primeira aba (Conta)
    // ------------------------------------------------------------------
    [HttpGet]
    public IActionResult Index() => RedirectToAction(nameof(Conta));

    // ------------------------------------------------------------------
    // INFORMAÇÕES PESSOAIS
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Informacoes()
    {
        var usuario = await CarregarUsuarioLogadoAsync();
        if (usuario is null) return IrParaLogin();

        var (nome, sobrenome) = SepararNome(usuario.Nome);
        var (paisTelefone, telefone) = SepararTelefone(usuario.Ouvinte?.Celular);

        var vm = new InformacoesPessoaisViewModel
        {
            Nome = nome,
            Sobrenome = sobrenome,
            Email = usuario.Email,
            PaisTelefone = paisTelefone,
            Telefone = telefone,
            DataNascimento = usuario.Ouvinte?.DataNasc
        };

        await PreencherMenuAsync(usuario, "Informacoes");
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Informacoes(InformacoesPessoaisViewModel vm)
    {
        var usuario = await CarregarUsuarioLogadoAsync();
        if (usuario is null) return IrParaLogin();

        var email = (vm.Email ?? string.Empty).Trim().ToLowerInvariant();
        var celular = JuntarTelefone(vm.PaisTelefone, vm.Telefone);

        if (ModelState.GetFieldValidationState(nameof(vm.Email)) != ModelValidationState.Invalid
            && await _context.Usuario.AnyAsync(u => u.Email == email && u.IdUsuario != usuario.IdUsuario))
            ModelState.AddModelError(nameof(vm.Email), "Este e-mail já está sendo usado por outra conta.");

        if (celular is not null
            && ModelState.GetFieldValidationState(nameof(vm.Telefone)) != ModelValidationState.Invalid
            && await _context.Ouvinte.AnyAsync(o => o.Celular == celular && o.IdOuvinte != usuario.IdUsuario))
            ModelState.AddModelError(nameof(vm.Telefone), "Este telefone já está cadastrado em outra conta.");

        if (!ModelState.IsValid)
        {
            await PreencherMenuAsync(usuario, "Informacoes");
            return View(vm);
        }

        var emailMudou = !string.Equals(usuario.Email, email, StringComparison.OrdinalIgnoreCase);

        usuario.Nome = JuntarNome(vm.Nome, vm.Sobrenome);
        usuario.Email = email;

        // Correção do erro do BCrypt usando PasswordHasher nativo do ASP.NET Core
        if (!string.IsNullOrWhiteSpace(vm.Senha))
        {
            var hasher = new PasswordHasher<Usuario>();
            usuario.Senha = hasher.HashPassword(usuario, vm.Senha);
        }

        var ouvinte = usuario.Ouvinte;
        if (ouvinte is null)
        {
            ouvinte = new Ouvinte { IdOuvinte = usuario.IdUsuario };
            _context.Ouvinte.Add(ouvinte);
        }
        ouvinte.Celular = celular;
        ouvinte.DataNasc = vm.DataNascimento?.Date;
        if (emailMudou) ouvinte.EmailVerif = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Erro ao salvar informações do usuário {IdUsuario}", usuario.IdUsuario);
            ModelState.AddModelError(string.Empty, "Não foi possível salvar agora. Tente novamente.");
            await PreencherMenuAsync(usuario, "Informacoes");
            return View(vm);
        }

        TempData["MensagemSucesso"] = "Informações pessoais atualizadas!";
        return RedirectToAction(nameof(Informacoes));
    }

    // ------------------------------------------------------------------
    // CONTA
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Conta()
    {
        var usuario = await CarregarUsuarioLogadoAsync();
        if (usuario is null) return IrParaLogin();

        var vm = new ContaViewModel
        {
            Nome = usuario.Nome,
            PaisOrigem = NormalizarPais(usuario.PaisOrigem) // Correção do erro 'Pais' / 'Paises'
        };
        await PreencherDadosSomenteLeituraAsync(vm, usuario);
        await PreencherMenuAsync(usuario, "Conta");
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanhoMaximoFoto + 1024 * 1024)]
    public async Task<IActionResult> Conta(ContaViewModel vm)
    {
        var usuario = await CarregarUsuarioLogadoAsync();
        if (usuario is null) return IrParaLogin();

        if (vm.Foto is { Length: > 0 })
            ValidarFoto(vm.Foto);

        if (!ModelState.IsValid)
        {
            await PreencherDadosSomenteLeituraAsync(vm, usuario);
            await PreencherMenuAsync(usuario, "Conta");
            return View(vm);
        }

        usuario.Nome = vm.Nome.Trim();
        usuario.PaisOrigem = NormalizarPais(vm.PaisOrigem); // Correção do erro 'Paises'

        string? fotoAntiga = null;
        if (vm.Foto is { Length: > 0 })
        {
            fotoAntiga = usuario.CaminhoFotoPerfil;
            usuario.CaminhoFotoPerfil = await SalvarFotoAsync(vm.Foto, usuario.IdUsuario);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Erro ao salvar conta do usuário {IdUsuario}", usuario.IdUsuario);
            ModelState.AddModelError(string.Empty, "Não foi possível salvar agora. Tente novamente.");
            await PreencherDadosSomenteLeituraAsync(vm, usuario);
            await PreencherMenuAsync(usuario, "Conta");
            return View(vm);
        }

        if (fotoAntiga is not null) ApagarFotoLocal(fotoAntiga);

        TempData["MensagemSucesso"] = "Conta atualizada!";
        return RedirectToAction(nameof(Conta));
    }

    // ------------------------------------------------------------------
    // SAIR
    // ------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair([FromServices] IAuthenticationSchemeProvider esquemas)
    {
        if (await esquemas.GetDefaultSignOutSchemeAsync() is not null)
            await HttpContext.SignOutAsync();

        if (HttpContext.Features.Get<ISessionFeature>() is not null)
            HttpContext.Session.Clear();

        return RedirectToAction("Index", "Home");
    }

    // ------------------------------------------------------------------
    // Auxiliares de Autenticação e Dados
    // ------------------------------------------------------------------

    private int? ObterIdUsuarioLogado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(claim, out var idClaim)) return idClaim;

        if (HttpContext.Features.Get<ISessionFeature>() is not null)
            return HttpContext.Session.GetInt32("IdUsuario");

        return null;
    }

    private async Task<Usuario?> CarregarUsuarioLogadoAsync()
    {
        var id = ObterIdUsuarioLogado();
        if (id is null) return null;

        return await _context.Usuario
            .Include(u => u.Ouvinte)
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !u.Excluido);
    }

    private IActionResult IrParaLogin() => RedirectToAction("Index", "Login");

    private async Task<string> ObterNomePlanoAsync(int idUsuario)
    {
        var agora = DateTime.Now;
        var plano = await (
            from a in _context.Assinatura
            join p in _context.Plano on a.IdPlano equals p.IdPlano
            where a.IdUsuario == idUsuario
                  && a.DataInicio <= agora
                  && (a.DataFinal == null || a.DataFinal >= agora)
            orderby a.DataInicio descending
            select p.Nome
        ).FirstOrDefaultAsync();

        return plano ?? "Gratuito";
    }

    private static string UrlFoto(Usuario usuario) =>
        string.IsNullOrWhiteSpace(usuario.CaminhoFotoPerfil) ? FotoPadrao : usuario.CaminhoFotoPerfil;

    private async Task PreencherMenuAsync(Usuario usuario, string menuAtivo)
    {
        ViewData["PerfilMenu"] = new PerfilMenuViewModel
        {
            Nome = PrimeiroNome(usuario.Nome),
            Plano = await ObterNomePlanoAsync(usuario.IdUsuario),
            FotoUrl = UrlFoto(usuario),
            MenuAtivo = menuAtivo
        };
    }

    private async Task PreencherDadosSomenteLeituraAsync(ContaViewModel vm, Usuario usuario)
    {
        vm.Plano = await ObterNomePlanoAsync(usuario.IdUsuario);
        vm.FotoUrl = UrlFoto(usuario);
    }

    // ------------------------------------------------------------------
    // Auxiliares de Formatação
    // ------------------------------------------------------------------
    private static string NormalizarPais(string? codigoPais) =>
    string.IsNullOrWhiteSpace(codigoPais) ? "BR" : codigoPais.Trim().ToUpperInvariant();
    private static string PrimeiroNome(string? nomeCompleto)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto)) return string.Empty;
        return nomeCompleto.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
    }
    private static (string Nome, string Sobrenome) SepararNome(string? nomeCompleto)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto))
            return (string.Empty, string.Empty);
        var partes = nomeCompleto.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var nome = partes[0];
        var sobrenome = partes.Length > 1 ? partes[1] : string.Empty;
        return (nome, sobrenome);
    }
    private static string JuntarNome(string? nome, string? sobrenome)
    {
        var n = (nome ?? string.Empty).Trim();
        var s = (sobrenome ?? string.Empty).Trim();
        return string.IsNullOrEmpty(s) ? n : $"{n} {s}";
    }
    private static (string PaisTelefone, string Telefone) SepararTelefone(string? celularCompleto)
    {
        if (string.IsNullOrWhiteSpace(celularCompleto))
            return ("+55", string.Empty);
        var limpo = celularCompleto.Trim();
        var espaco = limpo.IndexOf(' ');
        if (espaco > 0 && limpo.StartsWith('+'))
            return (limpo[..espaco], limpo[(espaco + 1)..].Trim());
        return ("+55", limpo);
    }
    private static string? JuntarTelefone(string? paisTelefone, string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            return null;
        var pais = string.IsNullOrWhiteSpace(paisTelefone) ? "+55" : paisTelefone.Trim();
        return $"{pais} {telefone.Trim()}";
    }
    // ------------------------------------------------------------------
    // Auxiliares de Upload de Foto
    // ------------------------------------------------------------------
    private void ValidarFoto(IFormFile foto)
    {
        var extensao = Path.GetExtension(foto.FileName).ToLowerInvariant();
        if (!ExtensoesFoto.Contains(extensao) || !foto.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError(nameof(ContaViewModel.Foto), "Envie uma imagem JPG, PNG ou WEBP.");
        else if (foto.Length > TamanhoMaximoFoto)
            ModelState.AddModelError(nameof(ContaViewModel.Foto), "A foto pode ter no máximo 5 MB.");
    }
    private async Task<string> SalvarFotoAsync(IFormFile foto, int idUsuario)
    {
        var pasta = Path.Combine(_env.WebRootPath, PastaFotos);
        Directory.CreateDirectory(pasta);
        var nomeArquivo = $"{idUsuario}_{Guid.NewGuid():N}{Path.GetExtension(foto.FileName).ToLowerInvariant()}";
        await using (var stream = System.IO.File.Create(Path.Combine(pasta, nomeArquivo)))
        {
            await foto.CopyToAsync(stream);
        }
        return $"/{PastaFotos}/{nomeArquivo}";
    }
    private void ApagarFotoLocal(string caminho)
    {
        if (!caminho.StartsWith($"/{PastaFotos}/", StringComparison.OrdinalIgnoreCase)) return;
        var arquivo = Path.Combine(_env.WebRootPath, PastaFotos, Path.GetFileName(caminho));
        try
        {
            if (System.IO.File.Exists(arquivo)) System.IO.File.Delete(arquivo);
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "Não foi possível apagar a foto antiga {Arquivo}", arquivo);
        }
    }
    [HttpGet]
    public IActionResult Configuracoes()
    {
        var model = new ConfiguracoesViewModel
        {
            // Preencha o Menu usando o mesmo método auxiliar que você já usa em Conta() e Informacoes()
            AjusteGrave = 50,
            Notificacoes = true,
            SincronizacaoNuvem = true
        };
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Configuracoes(ConfiguracoesViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        return RedirectToAction(nameof(Configuracoes));
    }
    [HttpGet]
    public IActionResult PerguntasFrequentes()
    {
        // Preencha o Menu lateral com o mesmo método auxiliar de Conta() / Informacoes()
        var model = new PerfilMenuViewModel
        {
            // NomeUsuario = ...,
            // NomePlano = ...
        };

        return View(model);
    }

}