
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicHub.Models;

namespace MusicHub.Controllers;

public class HomeController : Controller
{
    // Página inicial pública
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // Página de privacidade
    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    // Página de erro
    [AllowAnonymous]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
