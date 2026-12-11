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
        [HttpGet]
        public async Task<IActionResult> Index(
            string? Busca,
            string? tipoUsuario,
            bool? Excluido)
        {
            var consulta = _context.Usuario
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Busca))
            {
                consulta = consulta.Where(u =>
                    u.Nome.Contains(Busca) ||
                    u.Email.Contains(Busca));
            }
            if (Excluido.HasValue)
            {
                consulta = consulta.Where(u =>
                    u.Excluido == Excluido.Value);
            }
            if (tipoUsuario == "Ouvinte")
            {
                consulta = consulta.Where(u =>
                    _context.Ouvinte.Any(o =>
                        o.Id_Usuario == u.Id_Usuario));
            }
            else if (tipoUsuario == "Artista")
            {
                consulta = consulta.Where(u =>
                    _context.Artista.Any(a =>
                        a.Id_Usuario == u.Id_Usuario));
            }
            else if (tipoUsuario == "Administrador")
            {
                consulta = consulta.Where(u =>
                    _context.Administrador.Any(a =>
                        a.Id_Usuario == u.Id_Usuario));
            }

            ViewBag.Busca = Busca;
            ViewBag.TipoUsuario = tipoUsuario;
            ViewBag.Excluido = Excluido;

            var usuarios = await consulta
                .OrderBy(u => u.Nome)
                .ToListAsync();

            return View(usuarios);
        }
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = await _context.Usuario.FindAsync(model.Id_Usuario);

            if (usuario == null)
                return NotFound();
            bool emailExiste = await _context.Usuario.AnyAsync(u =>
                u.Email == model.Email &&
                u.Id_Usuario != model.Id_Usuario);

            if (emailExiste)
            {
                ModelState.AddModelError(nameof(model.Email),
                    "Este e-mail já está cadastrado.");

                return View(model);
            }
            var telefone = new string(model.Telefone.Where(char.IsDigit).ToArray());

            if (telefone.Length is not (10 or 11))
            {
                ModelState.AddModelError(nameof(model.Telefone),
                    "Informe um celular válido com DDD.");

                return View(model);
            }
            string? fotoAntiga = null;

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

                fotoAntiga = usuario.CaminhoFoto;
                usuario.CaminhoFoto = $"uploads/usuarios/{nomeArquivo}";
            }
            if (!string.IsNullOrWhiteSpace(model.Senha))
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
            }

            // Atualizar os dados
            usuario.Nome = model.Nome;
            usuario.Email = model.Email;
            usuario.Telefone = telefone;

            await _context.SaveChangesAsync();
            ApagarFoto(fotoAntiga);

            TempData["Sucesso"] = "Perfil atualizado com sucesso!";
            return RedirectToAction(nameof(Editar), new { id = usuario.Id_Usuario });
        }

        private void ApagarFoto(string? caminhoRelativo)
        {
            if (string.IsNullOrWhiteSpace(caminhoRelativo))
                return;

            try
            {
                var pastaUploads = Path.GetFullPath(
                    Path.Combine(_environment.WebRootPath, "uploads", "usuarios"));

                var arquivo = Path.GetFullPath(
                    Path.Combine(_environment.WebRootPath,
                        caminhoRelativo.TrimStart('/', '\\')));

        
                if (arquivo.StartsWith(pastaUploads + Path.DirectorySeparatorChar)
                    && System.IO.File.Exists(arquivo))
                {
                    System.IO.File.Delete(arquivo);
                }
            }
            catch (IOException)
            {
                // Ignora erros de I/O (arquivo em uso, etc.)
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
                return NotFound();
            usuario.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário desativado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reativar(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
                return NotFound();

            usuario.Excluido = false;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário reativado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
    }
}