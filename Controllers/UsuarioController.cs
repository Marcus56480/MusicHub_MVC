using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using Musichub_MVC.ViewModels;

namespace Musichub_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IWebHostEnvironment _environment;

        public UsuarioController(
            AppDbContext context,
            IWebHostEnvironment environment,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _environment = environment;
            _passwordHasher = passwordHasher;
        }

       // Substitua os DOIS métodos Editar (GET e POST) do UsuarioController por estes.
// Não esqueça do using no topo do arquivo:  using Musichub_MVC.ViewModels;  (já existe)

// ABRIR FORMULÁRIO DE EDIÇÃO
[HttpGet]
public async Task<IActionResult> Editar(int id)
{
    var usuario = await _context.Usuario
        .FirstOrDefaultAsync(u => u.Id_Usuario == id);

    if (usuario == null)
        return NotFound();

    var model = new EditarUsuarioViewModel
    {
        Id_Usuario = usuario.Id_Usuario,
        Nome = usuario.Nome,
        Email = usuario.Email,
        Telefone = usuario.Telefone,
        CaminhoFoto = usuario.CaminhoFoto
    };

    return View(model);
}

// SALVAR ALTERAÇÕES
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    var usuario = await _context.Usuario.FindAsync(model.Id_Usuario);

    if (usuario == null)
        return NotFound();

    // E-mail já pertence a outro usuário?
    bool emailExiste = await _context.Usuario.AnyAsync(u =>
        u.Email == model.Email &&
        u.Id_Usuario != model.Id_Usuario);

    if (emailExiste)
    {
        ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
        return View(model);
    }

    // Foto (opcional)
    if (model.Foto is { Length: > 0 })
    {
        var extensoes = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();

        if (!extensoes.Contains(extensao) || model.Foto.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(model.Foto),
                "Envie uma imagem JPG, PNG ou WEBP de até 2 MB.");
            return View(model);
        }

        var pasta = Path.Combine(_environment.WebRootPath, "uploads", "usuarios");
        Directory.CreateDirectory(pasta);

        var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
        using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        usuario.CaminhoFoto = $"/uploads/usuarios/{nomeArquivo}";
    }

    // Senha (só troca se foi preenchida)
    if (!string.IsNullOrWhiteSpace(model.Senha))
    {
        usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
    }

    usuario.Nome = model.Nome;
    usuario.Email = model.Email;
    usuario.Telefone = model.Telefone;

    await _context.SaveChangesAsync();

    TempData["Sucesso"] = "Perfil atualizado com sucesso!";

    return RedirectToAction(nameof(Index));
}
}
}

