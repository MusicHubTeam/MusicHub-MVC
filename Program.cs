using System.Security.Claims;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configura a conexão com o banco de dados.
// Sem .env (connection string vazia) em desenvolvimento, usa um banco FALSO
// em memória com dados de teste — só para abrir as telas sem SQL Server.
var conexao = builder.Configuration.GetConnectionString("ConexaoPadrao");
var usarBancoDeTeste = builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(conexao);

builder.Services.AddDbContext<MusicHubContext>(options =>
{
    if (usarBancoDeTeste)
        options.UseInMemoryDatabase("MusicHubTeste");
    else
        options.UseSqlServer(conexao);
});

// Registra o serviço de hash de senhas
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Configura a autenticação por Cookies

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AcessoNegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.AccessDeniedPath = "/Home/AcessoNegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

var app = builder.Build();

if (usarBancoDeTeste)
{
    app.Logger.LogWarning("Sem connection string: usando BANCO DE TESTE em memória (dados falsos).");
    try
    {
        using var escopo = app.Services.CreateScope();
        PreencherBancoDeTeste(escopo.ServiceProvider.GetRequiredService<MusicHubContext>());
    }
    catch (Exception ex)
    {
        // Não derruba o site: mostra no terminal o motivo de o banco de teste não ter sido preenchido.
        app.Logger.LogError(ex, "Falha ao preencher o banco de teste: {Mensagem}", ex.GetBaseException().Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication(); // Deve vir sempre antes de UseAuthorization
app.UseAuthentication();

// ------------------------------------------------------------------
// TESTE SEM LOGIN (só funciona com "dotnet run", em desenvolvimento)
// Finge que o usuário abaixo está logado, para abrir as páginas do perfil.
// Para usar outro usuário, troque o Id. Para desligar, coloque null.
// ------------------------------------------------------------------
string? idUsuarioTeste = "1";

if (app.Environment.IsDevelopment() && idUsuarioTeste is { } idTeste)
{
    app.Use(async (contexto, proximo) =>
    {
        if (contexto.User.Identity?.IsAuthenticated != true)
        {
            contexto.User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, idTeste) }, "TesteSemLogin"));
        }
        await proximo();
    });
}

app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();


// ------------------------------------------------------------------
// Dados falsos do banco de teste (só usados quando não há .env)
// ------------------------------------------------------------------
static void PreencherBancoDeTeste(MusicHubContext db)
{
    if (db.Usuario.Any()) return;

    var premium = new Plano
    {
        IdPlano = 1,
        Nome = "Premium",
        Descricao = "Sem anúncios e modo offline",
        Preco = 38.00m,
        SemAnuncios = true,
        ModoOffline = true
    };

    var usuario = new Usuario
    {
        IdUsuario = 1,
        Nome = "Usuário Teste",
        Email = "teste@musichub.com",
        Senha = "teste",
        PaisOrigem = "BR",
        DataCadastro = DateTime.Today.AddMonths(-4),
        Ouvinte = new Ouvinte
        {
            IdOuvinte = 1,
            Celular = "+55 (11) 91234-5678",
            DataNasc = new DateTime(2000, 5, 10)
        }
    };

    db.Plano.Add(premium);
    db.Usuario.Add(usuario);
    db.Assinatura.Add(new Assinatura
    {
        IdAssinatura = 1,
        IdUsuario = 1,
        IdPlano = 1,
        IdPlanoNavigation = premium,
        DataInicio = DateTime.Today.AddMonths(-3)
    });
    db.SaveChanges();
}
