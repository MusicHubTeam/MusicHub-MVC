using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using System.Diagnostics;


namespace MusicHub.Controllers

{
    [Authorize(Roles = "Artista, Administrador")]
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

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        await CarregarGeneros();
        return View();

    }
}
}

   