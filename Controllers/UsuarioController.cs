using Musichub_MVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Musichub_MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    public UsuarioController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var usuarios = await _context.Usuario
            .Where(u => u.Excluido != true)
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return View(usuarios);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        string? idLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode excluir a sua própria conta.";
            return RedirectToAction(nameof(Index));
        }

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Id_Usuario == id && u.Excluido != true);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado ou já excluído.";
            return RedirectToAction(nameof(Index));
        }

        usuario.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário \"{usuario.Nome}\" excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}