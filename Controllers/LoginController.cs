using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers
{
    public class LoginController(
        MusicHubContext context,
        IPasswordHasher<Usuario> passwordHasher,
        IWebHostEnvironment environment) : Controller
    {
        private readonly MusicHubContext _context = context;
        private readonly IPasswordHasher<Usuario> _passwordHasher = passwordHasher;
        private readonly IWebHostEnvironment _environment = environment;

        private bool EhEmailAdmin(string email)
        {
            return !string.IsNullOrWhiteSpace(email) &&
                   email.Trim().EndsWith("@musichub.com", StringComparison.OrdinalIgnoreCase);
        }

        private async Task AutenticarUsuarioAsync(Usuario usuario, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, role)
            };

            // usuário ligado a um artista também entra como "Artista" e ganha o painel dele
            if (role == "Usuario")
            {
                var idArtista = await _context.Artista
                    .Where(a => a.IdUsuario == usuario.IdUsuario && !a.Excluido)
                    .Select(a => (int?)a.IdArtista)
                    .FirstOrDefaultAsync();

                if (idArtista != null)
                {
                    claims.Add(new Claim(ClaimTypes.Role, "Artista"));
                    claims.Add(new Claim("IdArtista", idArtista.Value.ToString()));
                }
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));
        }

        private async Task<string> GerarProximoNifAsync()
        {
            var ultimoNif = await _context.Usuario
                .Where(u => u.Nif != null)
                .OrderByDescending(u => u.Nif)
                .Select(u => u.Nif)
                .FirstOrDefaultAsync();

            if (long.TryParse(ultimoNif, out long numeroAtual))
            {
                return (numeroAtual + 1).ToString("D9"); // Ex: 100000002 -> 100000003
            }

            return "100000001"; // Primeiro NIF caso não exista nenhum
        }


        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string loginInput = model.Email.Trim();
            string loginInputLower = loginInput.ToLower();

            Usuario? usuario = await _context.Usuario.FirstOrDefaultAsync(u =>
                (u.Email.ToLower() == loginInputLower || u.Nome == loginInput) && !u.Excluido);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail/usuário ou senha inválidos.");
                return View(model);
            }

            PasswordVerificationResult resultadoSenha;
            try
            {
                resultadoSenha = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, model.Senha);
            }
            catch (FormatException)
            {
                if (usuario.Senha == model.Senha)
                {
                    usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
                    await _context.SaveChangesAsync();
                    resultadoSenha = PasswordVerificationResult.Success;
                }
                else
                {
                    resultadoSenha = PasswordVerificationResult.Failed;
                }
            }

            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail/usuário ou senha inválidos.");
                return View(model);
            }

            if (resultadoSenha == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
                await _context.SaveChangesAsync();
            }

            // Se for e-mail @musichub.com, abre o popup pedindo o NIF antes de logar
            if (EhEmailAdmin(usuario.Email))
            {
                TempData["AdminPendenteId"] = usuario.IdUsuario;
                TempData["AbrirPopupNif"] = true;
                return View(model);
            }

            // Usuário comum entra direto
            await AutenticarUsuarioAsync(usuario, "Usuario");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidarNifAdmin(int idUsuario, string nif)
        {
            var usuario = await _context.Usuario.FindAsync(idUsuario);
            if (usuario == null || !EhEmailAdmin(usuario.Email))
            {
                return RedirectToAction("Index");
            }

            // Compara o NIF digitado com o NIF salvo no banco para este administrador
            bool nifValido = !string.IsNullOrWhiteSpace(nif) &&
                             !string.IsNullOrWhiteSpace(usuario.Nif) &&
                             usuario.Nif == nif.Trim();

            if (!nifValido)
            {
                TempData["AdminPendenteId"] = usuario.IdUsuario;
                TempData["AbrirPopupNif"] = true;
                TempData["ErroNif"] = "NIF incorreto para este administrador.";
                return View("Index", new LoginViewModel { Email = usuario.Email });
            }

            await AutenticarUsuarioAsync(usuario, "Admin");
            return RedirectToAction("Index", "Admin");
        }


        [HttpGet]
        public IActionResult Cadastrar()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new CadastrarUsuarioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
        {
            string emailNormalizado = model.Email?.Trim().ToLower() ?? "";
            string nomeNormalizado = model.Nome?.Trim() ?? "";

            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email.ToLower() == emailNormalizado);
            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }

            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "Formato de imagem inválido.");
                }

                if (model.Foto.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("Foto", "A foto deve ter no máximo 5 MB.");
                }
            }

            if (!string.IsNullOrWhiteSpace(model.PaisOrigem) &&
                !PaisValidoAttribute.ListaPaises.Any(p => p.Codigo == model.PaisOrigem))
            {
                ModelState.AddModelError("PaisOrigem", "Escolha um país da lista.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Usuario usuario = new Usuario
            {
                Nome = nomeNormalizado,
                Email = emailNormalizado,
                PaisOrigem = string.IsNullOrWhiteSpace(model.PaisOrigem) ? null : model.PaisOrigem.Trim(),
                DataCadastro = DateTime.Now,
                Excluido = false
            };

            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            if (model.Foto != null)
            {
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminhoArquivo = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminhoArquivo, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                usuario.CaminhoFotoPerfil = "/imgs/usuarios/" + nomeArquivo;
            }

            if (model.Foto != null)
            {
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminhoArquivo = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminhoArquivo, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                usuario.CaminhoFotoPerfil = "/imgs/usuarios/" + nomeArquivo;
            }

            // Gera o próximo NIF sequencial (ex: 100000003) se for e-mail @musichub.com
            if (EhEmailAdmin(usuario.Email))
            {
                usuario.Nif = await GerarProximoNifAsync();
            }

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            // Se cadastrou com @musichub.com, manda para o Login abrindo o popup do NIF
            if (EhEmailAdmin(usuario.Email))
            {
                TempData["AdminPendenteId"] = usuario.IdUsuario;
                TempData["AbrirPopupNif"] = true;
                TempData["NovoNifGerado"] = usuario.Nif;
                return RedirectToAction("Index");
            }

            await AutenticarUsuarioAsync(usuario, "Usuario");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
}
