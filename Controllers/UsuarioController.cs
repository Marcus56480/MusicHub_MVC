using Microsoft.AspNetCore.Mvc;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using System.Threading.Tasks;

namespace Musichub_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;

        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        } 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            [Bind("Id_Usuario,Nome,Email,Telefone")]Usuario dados)
        {
            if (!ModelState.IsValid)
            {
                return View(dados);
            }

            var usuario = await _context.Usuario
                .FindAsync(dados.Id_Usuario);

            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Nome = dados.Nome;
            usuario.Email = dados.Email;
            usuario.Telefone = dados.Telefone;

            await _context.SaveChangesAsync();

            return RedirectToAction("Editar",
                new { id = usuario.Id_Usuario });
        }

}}
    

