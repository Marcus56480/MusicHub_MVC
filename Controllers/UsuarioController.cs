using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using Musichub_MVC.ViewModels;
using System.Security.Claims;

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
                ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
                return View(model);
            }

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

        private async Task CarregarGeneros()
        {
            ViewBag.Genero = await _context.Genero
                .OrderBy(c => c.Nome_Genero)
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            // carrega os cursos cadastrados
            await CarregarGeneros();

            return View(new CadastrarUsuarioViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
        {
            if (model.TipoUsuario != "Artista" && model.TipoUsuario != "Administrador" && model.TipoUsuario != "Ouvinte")
            {
                ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");
            }

            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "O email informado já existe");
            }

            bool telefoneExiste = await _context.Usuario.AnyAsync(u => u.Telefone == model.Telefone);

            if (telefoneExiste)
            {
                ModelState.AddModelError("Telefone", "O numero de telefone indormado já existe");
            }

            if (model.TipoUsuario == "Administrador")
            {
                if (string.IsNullOrWhiteSpace(model.NIF))
                {
                    ModelState.AddModelError("NIF", "Informe um numero de NIF");
                }

                bool nifExiste = await _context.Administrador.AnyAsync(a => a.NIF == model.NIF);

                if (nifExiste)
                {
                    ModelState.AddModelError("NIF", "O numero de NIF informado já existe");
                }
            }

            if (model.TipoUsuario == "Artista")
            {
                if (!string.IsNullOrWhiteSpace(model.NomeArtistico))
                {
                    bool nomeExiste = await _context.Artista.AnyAsync(a => a.NomeArtistico == model.NomeArtistico);

                    if (nomeExiste)
                    {
                        ModelState.AddModelError("NomeArtistico", "O nome artistico já está em uso");
                    }
                }

                if (model.Id_Genero == null)
                {
                    ModelState.AddModelError("Id_Genero", "Selecione o gênero");
                }
            }

            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName);

                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "O formato da foto adicionado é invalido");
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarGeneros();
                return View(model);
            }

            Usuario usuario = new Usuario
            {
                Nome = model.Nome,
                Email = model.Email,
                Telefone = model.Telefone,
                DataCadastro = DateTime.Now,
                Excluido = false
            };

            usuario.Senha = _passwordHasher.HashPassword(usuario, model.senha);

            if (model.Foto != null)
            {
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                var NomeArquivo = Guid.NewGuid().ToString() + extensao;

                var caminhoFoto = Path.Combine(pasta, NomeArquivo);

                using (var stream = new FileStream(caminhoFoto, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                usuario.CaminhoFoto = "imgs/usuarios/" + NomeArquivo;
            }

            _context.Usuario.Add(usuario);

            if (model.TipoUsuario == "Artista")
            {
                Artista artista = new Artista
                {
                    Id_UsuarioNavigation = usuario,
                    NomeArtistico = model.NomeArtistico,
                    Id_Genero = model.Id_Genero!.Value
                };

                _context.Artista.Add(artista);
            }

            else if (model.TipoUsuario == "Administrador")
            {
                Administrador administrador = new Administrador
                {
                    Id_UsuarioNavigation = usuario,
                    NIF = model.NIF!,
                    Nivel_Acesso = 1
                };

                _context.Administrador.Add(administrador);
            }

            else
            {
                _context.Ouvinte.Add(new Ouvinte
                {
                    Id_UsuarioNavigation = usuario
                });
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Novo usuario cadastrado com sucesso";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? Busca, int? IdUsuario, string? tipoUsuario, bool? Excluido)
        {
            var consulta = _context.Usuario
                .Include(u => u.Ouvinte)
                .Include(u => u.Administrador)
                .Include(u => u.Artista)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Busca))
            {
                consulta = consulta.Where(u => u.Nome.Contains(Busca) || u.Email.Contains(Busca));
            }

            if (Excluido == true)
            {
                consulta = consulta.Where(u => u.Excluido == true);
            }
            else if (Excluido == false)
            {
                consulta = consulta.Where(u => u.Excluido == false);
            }

            if (IdUsuario.HasValue)
            {
                consulta = consulta.Where(u => u.Ouvinte != null && u.Id_Usuario == IdUsuario.Value);
            }

            if (tipoUsuario == "Ouvinte")
            {
                consulta = consulta.Where(u => u.Ouvinte.Any());
            }

            else if (tipoUsuario == "Artista")
            {
                consulta = consulta.Where(u => u.Artista.Any());
            }

            else if (tipoUsuario == "Administrador")
            {
                consulta = consulta.Where(u => u.Administrador.Any());
            }

            ViewBag.busca = Busca;
            ViewBag.IdUsuario = IdUsuario;
            ViewBag.TipoUsuario = tipoUsuario;
            ViewBag.Excluido = Excluido;

            var usuarios = await consulta
                .OrderBy(u => u.Nome)
                .ToListAsync();

            var viewModel = new ListarUsuariosViewModel
            {
                Usuarios = usuarios,
                Busca = Busca,
                TipoUsuario = tipoUsuario,
                Excluido = Excluido
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            var idUsuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (idUsuarioLogado == id.ToString())
            {
                TempData["Erro"] = "Você não pode excluir sua propria conta";

                return RedirectToAction("Index");
            }

            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Id_Usuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuario excluido com sucesso";

            return RedirectToAction("Index");
        }

        [HttpGet]

        public async Task<IActionResult> ListarMusica(int id)
        {
            var usuario = await _context.Usuario
          .Include(u => u.Artista)
          .Include(u => u.Ouvinte)
          .FirstOrDefaultAsync(u => u.Id_Usuario == id);

            //Verifica se usuário existe

            if (usuario == null)
            {
                return NotFound();
            }

            var viewModel = new ListarMusicaViewModels
            {
                Musica = await _context.Musica
                    .Include(m => m.Id_ArtistaNavigation)
                    .Include(m => m.Id_GeneroNavigation)
                    .ToListAsync()
            };

            return View("ListarMusica", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ListarMusica(ListarMusicaViewModels model)
        {


            var consulta = _context.Musica
        .Include(m => m.Id_ArtistaNavigation)
        .Include(m => m.Id_GeneroNavigation)
        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.Busca))
            {
                consulta = consulta.Where(m => m.NomeMusica.Contains(model.Busca)); // Ajuste "Titulo" para o nome da propriedade na sua Model Musica
            }

            if (model.Id_Musica > 0)
            {
                consulta = consulta.Where(m => m.Id_Musica == model.Id_Musica);
            }

            if (model.Id_Artista > 0)
            {
                consulta = consulta.Where(m => m.Id_Artista == model.Id_Artista);
            }

            if (model.Id_Genero > 0)
            {
                consulta = consulta.Where(m => m.Id_Genero == model.Id_Genero);
            }

            model.Musica = await consulta.ToListAsync();

            return View("ListarMusica", model);

        }
    }


}

