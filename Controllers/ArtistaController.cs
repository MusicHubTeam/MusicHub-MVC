using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers
{
    // [Authorize(Roles = "Artista, Administrador")]
    public class ArtistaController : Controller
    {
        private readonly MusicHubContext _context;
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] ExtensoesPermitidas =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public ArtistaController(
            MusicHubContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private async Task CarregarGeneros()
        {
            ViewBag.Generos = await _context.Genero
                .OrderBy(g => g.Nome)
                .ToListAsync();
        }

        // Salva a foto em wwwroot/imgs/usuarios e retorna o nome do arquivo gerado
        private async Task<string> SalvarFoto(IFormFile foto)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(foto.FileName).ToLower();
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;
            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }

            return nomeArquivo;
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarGeneros();
            return View(new CadastrarArtistaViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(CadastrarArtistaViewModel model)
        {
            if (model.Biografia != null && model.Biografia.Length > 500)
            {
                ModelState.AddModelError("Biografia", "A biografia não pode exceder 500 caracteres.");
            }

            if(model.CodVerifEmail != null && model.CodVerifEmail.Length > 10)
            {
                ModelState.AddModelError("CodVerifEmail", "O código de verificação de email não pode exceder 10 caracteres.");
            }

            if (!string.IsNullOrWhiteSpace(model.CodVerifEmail) &&
                await _context.Artista.AnyAsync(a => a.CodVerifEmail == model.CodVerifEmail))
            {
                ModelState.AddModelError("CodVerifEmail", "O código de verificação de email já está em uso.");
            }

            if (!string.IsNullOrWhiteSpace(model.Caeipi) &&
                await _context.Artista.AnyAsync(a => a.Caeipi == model.Caeipi))
            {
                ModelState.AddModelError("Caeipi", "O campo Nome Caeipi já está em uso.");
            }

            if (!string.IsNullOrWhiteSpace(model.NomeArtistico) &&
                await _context.Artista.AnyAsync(a => a.NomeArtistico == model.NomeArtistico))
            {
                ModelState.AddModelError("NomeArtistico", "O campo Nome Artístico já está em uso.");
            }

            if (!model.DataNasc.HasValue)
            {
                ModelState.AddModelError("DataNasc", "Informe a data de nascimento.");
            }
            else if (model.DataNasc.Value >= DateTime.Today)
            {
                ModelState.AddModelError("DataNasc", "Data de nascimento inválida");
            }

            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                if (!ExtensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "O arquivo selecionado não é de um formato permitido. Utilize um arquivo .png, .jpg, .jpeg ou .webp");
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarGeneros();
                return View(model);
            }

            // IdArtista é gerado pelo banco
            Artista artista = new Artista
            {
                Caeipi = model.Caeipi,
                NomeArtistico = model.NomeArtistico,
                DataNasc = model.DataNasc,
                CodVerifEmail = model.CodVerifEmail,
                EmailVerif = model.EmailVerif,
                Biografia = model.Biografia,
                Excluido = model.Excluido
            };

            if (model.Foto != null)
            {
                // Artista não possui propriedade Foto, então o arquivo é salvo
                // na pasta, mas não é associado à entidade.
                await SalvarFoto(model.Foto);
            }

            _context.Artista.Add(artista);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista cadastrado com sucesso!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var artista = await _context.Artista.FindAsync(id);

            if (artista == null)
            {
                return NotFound();
            }

            var model = new EditarArtistaViewModel
            {
                IdArtista = artista.IdArtista,
                Caeipi = artista.Caeipi,
                NomeArtistico = artista.NomeArtistico,
                DataNasc = artista.DataNasc,
                CodVerifEmail = artista.CodVerifEmail,
                EmailVerif = artista.EmailVerif,
                Biografia = artista.Biografia,
                Excluido = artista.Excluido
            };

            await CarregarGeneros();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(EditarArtistaViewModel model)
        {
            if (model.Biografia != null && model.Biografia.Length > 500)
            {
                ModelState.AddModelError("Biografia", "A biografia não pode exceder 500 caracteres.");
            }

            if (model.DataNasc.HasValue && model.DataNasc.Value >= DateTime.Today)
            {
                ModelState.AddModelError("DataNasc", "Data de nascimento inválida");
            }

            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                if (!ExtensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "O arquivo selecionado não é de um formato permitido. Utilize um arquivo .png, .jpg, .jpeg ou .webp");
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarGeneros();
                return View(model);
            }

            var artista = await _context.Artista.FindAsync(model.IdArtista);

            if (artista == null)
            {
                return NotFound();
            }

            artista.Caeipi = model.Caeipi;
            artista.NomeArtistico = model.NomeArtistico;
            artista.DataNasc = model.DataNasc;
            artista.CodVerifEmail = model.CodVerifEmail;
            artista.EmailVerif = model.EmailVerif;
            artista.Biografia = model.Biografia;
            artista.Excluido = model.Excluido;

            if (model.Foto != null)
            {
                // Artista não possui propriedade Foto, então o arquivo é salvo
                // na pasta, mas não é associado à entidade.
                await SalvarFoto(model.Foto);
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista atualizado com sucesso!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var artistas = await _context.Artista.ToListAsync();
            return View(artistas);
        }

        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            // Busca o artista pelo ID
            var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id);

            if (artista == null)
            {
                return NotFound();
            }

            // Exclusão lógica
            artista.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista excluído com sucesso";

            return RedirectToAction("Index");
        }


[HttpGet]
public async Task<IActionResult> Perfil(int id)
{
    var artista = await _context.Artista
        .AsNoTracking()
        .FirstOrDefaultAsync(a =>
            a.IdArtista == id && !a.Excluido);

    if (artista == null)
    {
        return NotFound();
    }

    var model = new ArtistaPerfilViewModel
    {
        IdArtista = artista.IdArtista,
        NomeArtistico = artista.NomeArtistico,
        Caeipi = artista.Caeipi,
        DataNasc = artista.DataNasc,
        Biografia = artista.Biografia,
        CaminhoFoto = artista.CaminhoFoto
    };

    return View(model);
}

    }
}