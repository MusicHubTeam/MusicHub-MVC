using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;


[Authorize(Roles = "Administrador,Aluno")]
public class MusicaController : Controller
{


    private readonly IWebHostEnvironment _environment;

    private readonly MusicHubContext _context;


    public MusicaController(MusicHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Musica> musicas = await _context.Musica.Include(m => m.IdArtistaNavigation)
            .Include(m => m.Letra)
            .Include(m => m.CapaUrl)
            .Include(m => m.Titulo)
            .ToListAsync();
        return View(musicas);
    }

    private async Task CarregarMusicas()
    {
        ViewBag.Musica = await _context.Musica
        .OrderBy(m => m.Titulo)
        .ToListAsync();
    }


    [HttpGet]
    public async Task<IActionResult> Adicionar()
    {
        await CarregarMusicas();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(AdicionarMusicaViewModel model)
    {
        if (model.Titulo == null || model.IdGenero == 0 || model.CapaUrl == null || model.DataLancamento == default || model.DuracaoSeg == default || model.Letra == null)
        {
            ModelState.AddModelError(string.Empty, "Todos os campos são obrigatórios.");
            await CarregarMusicas();
            return View(model);
        }

        bool tituloExiste = await _context.Musica.AnyAsync(m => m.Titulo == model.Titulo);
        if (tituloExiste)
        {
            ModelState.AddModelError(string.Empty, "Já existe uma música com esse título.");
            await CarregarMusicas();
            return View(model);
        }

        bool idGeneroExiste = await _context.Genero.AnyAsync(g => g.IdGenero == model.IdGenero);
        if (!idGeneroExiste)
        {
            ModelState.AddModelError(string.Empty, "O gênero selecionado não existe.");
            await CarregarMusicas();
            return View(model);
        }

        Musica novaMusica = new Musica
        {
            Titulo = model.Titulo,
            IdGenero = model.IdGenero,
            CapaUrl = model.CapaUrl.FileName, // Salvar apenas o nome do arquivo
            DataLancamento = model.DataLancamento,
            DuracaoSeg = model.DuracaoSeg,
            Excluido = false
        };

        if (model.CapaUrl != null)
        {
            var extensao = Path.GetExtension(model.CapaUrl.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            //Verifica se a extensão do arquivo está entre as permitidas

            //Contains(extensao) -> Verifica se determinado valor está dentro do array
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "O arquivo selecionado não é de um formato permitido. Utilize um arquivo .png, .jpg, .jpeg ou .webp");
            }

            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            extensao = Path.GetExtension(model.CapaUrl.FileName).ToLower();

            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            //Monta o caminho completo do arquivo
            var caminho = Path.Combine(pasta, nomeArquivo);

            //Salva a imagem
            //FileStream(): classe utilizada para realizar operações de leitura e escrita em arquivos
            //FileMdoe.Create: Cria um novo arquivo ou sobreescreve um arquivo existente
            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                //CopyToAsync(stream): copia o conteúdo da foto que o usuário enviou (model.Foto) enviando para o arquivo.
                await model.CapaUrl.CopyToAsync(stream);
            }

            //Define o caminho da foto no banco de dados
            novaMusica.CapaUrl = "/imgs/CapaUrl/" + nomeArquivo;


        _context.Musica.Add(novaMusica);

        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário cadastrado com sucesso";

        return RedirectToAction("Index");



    }


    [HttpGet]
    public async Task<IActionResult> Index(string? busca,int? IdMusica, string? IdGeneroNavigation, string? IdArtistaNavigation ,bool? excluido)
    {
        //Cria a consulta dos usuários e seus relacionamentos (JOIN)
        var consulta = _context.Musica
            //Carrega os dados do aluno e do curso associado a ele
            //Include: carrega um relacionamento direto da entidade principal (Usuário)
            .Include(m => m.MusicaArtista)
                //ThenInclude carrega o relacionamento direto da entidade incluida anteriormente (Aluno)
                .ThenInclude(a => a!.IdMusicaNavigation)
            .Include(m => m.IdArtistaNavigation)
            .Include(m => m.Titulo)
            //.AsQueryable(): permite construir a consulta antes de executá-la
            //Possibilita adicionar filtros, ordenações e outras condições antes da busca no banco de dados
            .AsQueryable();

             if (!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(u =>
            u.Titulo.Contains(busca) ||
            u.IdArtistaNavigation != null && u.IdArtistaNavigation.ToString()!.Contains(busca) ||
            u.MusicaArtista.Any(ma =>
                ma.IdMusicaNavigation != null &&
                ma.IdMusicaNavigation.Titulo.Contains(busca))
            );
        }
          //Filtra pelo curso selecionado
        if (!string.IsNullOrWhiteSpace(IdGeneroNavigation))
        {
            consulta = consulta.Where(u => u.IdGeneroNavigation != null &&
                u.IdGeneroNavigation.ToString()!.Contains(IdGeneroNavigation));
        }
          await CarregarMusicas();

        ViewBag.Busca = busca;
        ViewBag.Titulo = busca;
        ViewBag.IdArtista = busca;
        ViewBag.IdGenero = IdGeneroNavigation;
        ViewBag.Excluido = excluido;

        return View(await consulta.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int IdMusica)
    {
var musica = await _context.Musica
    .FirstOrDefaultAsync(m => m.IdMusica == IdMusica);

        if (musica == null)
        {
            return NotFound();
        }

        musica.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música excluída com sucesso.";

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int IdMusica)
    {
        var musica = await _context.Musica.FindAsync(IdMusica);

        if (musica == null)
        {
            return NotFound();
        }

        var model = new EditarMusicaViewModel
        {
            Titulo = musica.Titulo!,
            IdGenero = musica.IdGenero,
            CapaUrl = musica.CapaUrl!, // Salvar apenas o nome do arquivo
            DataLancamento = (DateTime)musica.DataLancamento!,
            DuracaoSeg = (TimeOnly)musica.DuracaoSeg!,
            IdMusica = musica.IdMusica
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EditarMusicaViewModel model)
    {
         var consulta = _context.Musica.AsQueryable();
        string busca = model.Titulo ?? string.Empty;

        consulta = consulta.Where(u =>
            u.Titulo.Contains(busca) ||
            u.IdArtistaNavigation != null && u.IdArtistaNavigation.ToString()!.Contains(busca) ||
            u.MusicaArtista.Any(ma =>
                ma.IdMusicaNavigation != null &&
                ma.IdMusicaNavigation.Titulo.Contains(busca)));


        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var musica = await _context.Musica.FindAsync(model.IdMusica);

        if (musica == null)
        {
            return NotFound();
        }

        musica.Titulo = model.Titulo!;
        musica.IdGenero = model.IdGenero;
        musica.CapaUrl = model.CapaUrl;
        musica.DataLancamento = model.DataLancamento;
        musica.DuracaoSeg = model.DuracaoSeg;

        if (model.Titulo == null || model.IdGenero == 0 || model.CapaUrl == null || model.DataLancamento == default || model.DuracaoSeg == default || model.Letra == null)
        {
            ModelState.AddModelError(string.Empty, "Todos os campos são obrigatórios.");
            await CarregarMusicas();
            return View(model);
        }

        bool tituloExiste = await _context.Musica.AnyAsync(m => m.Titulo == model.Titulo && m.IdMusica != model.IdMusica);
        if (tituloExiste)
        {
            ModelState.AddModelError(string.Empty, "Já existe uma música com esse título.");
            await CarregarMusicas();
            return View(model);
        }

        bool idGeneroExiste = await _context.Genero.AnyAsync(g => g.IdGenero == model.IdGenero);
        if (!idGeneroExiste)
        {
            ModelState.AddModelError(string.Empty, "O gênero selecionado não existe.");
            await CarregarMusicas();
            return View(model);
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música editada com sucesso.";

        return RedirectToAction("Index");
    }

}