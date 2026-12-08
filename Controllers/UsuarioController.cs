using Musichub_MVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Musichub_MVC.Controllers;

// Só quem está logado como Administrador acessa qualquer ação deste controller.
// (usa a Claim de Role criada no LoginController)
[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    // permite consultar e manipular os dados do banco
    private readonly AppDbContext _context;

    public UsuarioController(AppDbContext context)
    {
        _context = context;
    }

    // Lista os usuários que ainda não foram excluídos
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Excluido é "bool?" (pode ser nulo no banco).
        // "!= true" considera ativo tanto o false quanto o nulo.
        var usuarios = await _context.Usuario
            .Where(u => u.Excluido != true)
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return View(usuarios);
    }

    // Exclusão LÓGICA: o usuário continua no banco, só é marcado como excluído.
    // [HttpPost] -> nunca exclua com GET, senão um simples link ou imagem poderia disparar a exclusão.
    // [ValidateAntiForgeryToken] -> só aceita o formulário gerado pela nossa própria tela.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        // impede o administrador de excluir a própria conta
        // (o Id do usuário logado está na Claim NameIdentifier, criada no login)
        string? idLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode excluir a sua própria conta.";
            return RedirectToAction(nameof(Index));
        }

        // busca só usuários que ainda não foram excluídos
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Id_Usuario == id && u.Excluido != true);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado ou já excluído.";
            return RedirectToAction(nameof(Index));
        }

        // marca como excluído e salva
        usuario.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário \"{usuario.Nome}\" excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}