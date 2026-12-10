using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using Musichub_MVC.ViewModels;

namespace Musichub_MVC.Controllers;

public class CadastroController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly ILogger<CadastroController> _logger;

    public CadastroController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher, ILogger<CadastroController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    // =====================================================================
    // OUVINTE  ->  /Cadastro
    // =====================================================================
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CadastroViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Usuario? usuario = await CriarUsuarioAsync(model);

        if (usuario == null)
        {
            return View(model);
        }

        // O perfil é definido pela tabela onde o usuário ganha uma linha: aqui, Ouvinte.
        usuario.Ouvinte.Add(new Ouvinte());

        if (!await SalvarAsync(usuario))
        {
            return View(model);
        }

        return RedirectToAction("Index", "Login");
    }

    // =====================================================================
    // ARTISTA  ->  /Cadastro/Artista
    // =====================================================================
    [HttpGet]
    public IActionResult Artista()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Artista(CadastroArtistaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Usuario? usuario = await CriarUsuarioAsync(model);

        if (usuario == null)
        {
            return View(model);
        }

        // Aqui o perfil é Artista. Músicas, álbuns etc. o próprio artista cadastra depois.
        usuario.Artista.Add(new Artista { NomeArtistico = model.NomeArtistico.Trim() });

        if (!await SalvarAsync(usuario))
        {
            return View(model);
        }

        return RedirectToAction("Index", "Login");
    }

    // =====================================================================
    // Partes comuns aos dois cadastros
    // =====================================================================

    // Valida telefone, confere e-mail/telefone duplicados e monta o Usuario (senha com hash).
    // Devolve null se algo estiver errado; os erros já ficam no ModelState.
    private async Task<Usuario?> CriarUsuarioAsync(CadastroViewModel model)
    {
        string email = model.Email.Trim();
        string? telefone = NormalizarTelefone(model.Telefone);

        if (telefone == null)
        {
            ModelState.AddModelError(nameof(model.Telefone), "Informe um telefone válido com DDD.");
            return null;
        }

        // Não filtra por Excluido: os índices únicos do banco valem também para contas excluídas logicamente.
        if (await _context.Usuario.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
        }

        if (await _context.Usuario.AnyAsync(u => u.Telefone == telefone))
        {
            ModelState.AddModelError(nameof(model.Telefone), "Este telefone já está cadastrado.");
        }

        if (!ModelState.IsValid)
        {
            return null;
        }

        var usuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            Email = email,
            Telefone = telefone,
            Senha = string.Empty,
            Excluido = false
        };

        usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

        return usuario;
    }

    private async Task<bool> SalvarAsync(Usuario usuario)
    {
        _context.Usuario.Add(usuario);

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            // O erro real (inclusive a mensagem do SQL Server) aparece no terminal / janela Saída do Visual Studio
            _logger.LogError(ex, "Falha ao salvar o cadastro.");
            ModelState.AddModelError("", "Não foi possível concluir o cadastro. Tente novamente.");
            return false;
        }
    }

    // Guarda só os dígitos, com o código do país: "+55 (11) 91234-5678" -> "5511912345678"
    private static string? NormalizarTelefone(string telefone)
    {
        string digitos = new string(telefone.Where(char.IsDigit).ToArray());

        if (digitos.Length == 13 && digitos.StartsWith("55"))
        {
            return digitos;
        }

        if (digitos.Length == 11)
        {
            return "55" + digitos;
        }

        return null;
    }
}