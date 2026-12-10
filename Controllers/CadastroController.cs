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

    public CadastroController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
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

        string email = model.Email.Trim();
        string? telefone = NormalizarTelefone(model.Telefone);

        if (telefone == null)
        {
            ModelState.AddModelError(nameof(model.Telefone), "Informe um telefone válido com DDD.");
            return View(model);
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
            return View(model);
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

        // Perfil padrão: sem uma linha em Ouvinte, o login recusa o usuário ("não possui um perfil do tipo selecionado").
        usuario.Ouvinte.Add(new Ouvinte());

        _context.Usuario.Add(usuario);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Não foi possível concluir o cadastro. Tente novamente.");
            return View(model);
        }

        return RedirectToAction("Index", "Login");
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