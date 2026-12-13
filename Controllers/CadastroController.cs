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

            usuario.Ouvinte.Add(new Ouvinte());

        if (!await SalvarAsync(usuario))
        {
            return View(model);
        }

        return RedirectToAction("Index", "Login");
    }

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

         usuario.Artista.Add(new Artista { NomeArtistico = model.NomeArtistico.Trim() });

        if (!await SalvarAsync(usuario))
        {
            return View(model);
        }

        return RedirectToAction("Index", "Login");
    }


    private async Task<Usuario?> CriarUsuarioAsync(CadastroViewModel model)
    {
        string email = model.Email.Trim();
        string? telefone = NormalizarTelefone(model.Telefone);

        if (telefone == null)
        {
            ModelState.AddModelError(nameof(model.Telefone), "Informe um telefone válido com DDD.");
            return null;
        }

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
        
            _logger.LogError(ex, "Falha ao salvar o cadastro.");
            ModelState.AddModelError("", "Não foi possível concluir o cadastro. Tente novamente.");
            return false;
        }
    }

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