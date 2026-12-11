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

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, "Usuario")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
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

            // País é opcional, mas se vier precisa ser um código da lista (o banco guarda 2 letras)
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

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, "Usuario")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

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
