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
    public class UsuarioController(
        MusicHubContext context,
        IPasswordHasher<Usuario> passwordHasher,
        IWebHostEnvironment environment) : Controller
    {
        private readonly MusicHubContext _context = context;
        private readonly IPasswordHasher<Usuario> _passwordHasher = passwordHasher;
        private readonly IWebHostEnvironment _environment = environment;

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View("~/Views/Login/Cadastrar.cshtml", new CadastrarUsuarioViewModel());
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
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Login/Cadastrar.cshtml", model);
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

            // Cria as claims e autentica o usuário imediatamente após o cadastro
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
    }
}
