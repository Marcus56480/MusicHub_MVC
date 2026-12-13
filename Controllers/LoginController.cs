using Musichub_MVC.Data;
using Musichub_MVC.ViewModels;
using Musichub_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Musichub_MVC.Controllers;

public class LoginController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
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
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Usuario usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

        if (usuario == null)
        {
            ModelState.AddModelError("", "E-mail ou senha inválidos.");
            return View(model);
        }

        var resultadoSenha = _passwordHasher.VerifyHashedPassword(
            usuario,   
            usuario.Senha, 
            model.Senha 
        );

        if (resultadoSenha == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "E-mail ou senha inválidos.");
            return View(model);
        }

        if (resultadoSenha == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            await _context.SaveChangesAsync();
        }

        bool Administrador = await _context.Administrador.AnyAsync(a => a.Id_Usuario == usuario.Id_Usuario);
        bool Ouvinte = await _context.Ouvinte.AnyAsync(a => a.Id_Usuario == usuario.Id_Usuario);
        bool Artista = await _context.Artista.AnyAsync(a => a.Id_Usuario == usuario.Id_Usuario);

        bool temPerfil = model.TipoUsuario switch
        {
            "Ouvinte" => Ouvinte,
            "Artista" => Artista,
            "Administrador" => Administrador,
            _ => false
        };

        if (!temPerfil)
        {
            ModelState.AddModelError("", "Este usuário não possui um perfil do tipo selecionado.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id_Usuario.ToString()),

            new Claim(ClaimTypes.Name, usuario.Nome),
            
            new Claim(ClaimTypes.Email, usuario.Email),

            new Claim(ClaimTypes.Role, model.TipoUsuario)
        };

        var identidade = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identidade);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        if (model.TipoUsuario == "Administrador")
        {
            return RedirectToAction("Index", "Usuario");
        }

        return RedirectToAction("Biblioteca", "Biblioteca");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Login");
    }

    [HttpGet]
    // [Authorize]
    public IActionResult AcessoNegado()
    {
        return View();
    }

}