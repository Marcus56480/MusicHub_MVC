using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using System.Threading.Tasks;
using Musichub_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;


namespace Musichub_MVC.Controllers
{
    // [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IWebHostEnvironment _enviroment;



        public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _enviroment = environment;
            _passwordHasher = passwordHasher;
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
            [Bind("Id_Usuario,Nome,Email,Telefone")] Usuario dados)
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
                if (!string.IsNullOrWhiteSpace(model.NomeArtisico))
                {
                    bool nomeExiste = await _context.Artista.AnyAsync(a => a.NomeArtistico == model.NomeArtisico);

                    if (nomeExiste)
                    {
                        ModelState.AddModelError("NomeArtistico", "O nome artistico já está em uso");
                    }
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
                var pasta = Path.Combine(_enviroment.WebRootPath, "imgs", "usuarios");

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
                    NomeArtistico = model.NomeArtisico,
                    Id_Genero = model.Id_Genero!.Value
                };

                _context.Artista.Add(artista);
            }

            if (model.TipoUsuario == "Administrador")
            {
                Administrador administrador = new Administrador
                {
                    Id_UsuarioNavigation = usuario,
                    NIF = model.NIF!,
                    Nivel_Acesso = 1
                };

                _context.Administrador.Add(administrador);
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Novo usuario cadastrado com sucesso";

            return View("Cadastrar");
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? Busca, int? IdUsuario, string? tipoUsuario, bool? Excluido)
        {
            var consulta = _context.Usuario
                .Include(u => u.Ouvinte)
                .Include(u => u.Administrador)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Busca))
            {
                consulta = consulta.Where(u => u.Nome.Contains(Busca) || u.Email.Contains(Busca));
            }

            if (IdUsuario.HasValue)
            {
                consulta = consulta.Where(u => u.Ouvinte != null && u.Id_Usuario == IdUsuario.Value);
            }

            if (tipoUsuario == "Ouvinte")
            {
                consulta = consulta.Where(u => u.Ouvinte != null);
            }

            else if (tipoUsuario == "Artista")
            {
                consulta = consulta.Where(u => u.Artista != null);
            }

            else if (tipoUsuario == "Administrador")
            {
                consulta = consulta.Where(u => u.Administrador != null);
            }

            ViewBag.busca = Busca;
            ViewBag.IdUsuario = IdUsuario;
            ViewBag.TipoUsuario = tipoUsuario;
            ViewBag.Excluido = Excluido;

            var usuarios = await consulta
                .OrderBy(u => u.Nome)
                .ToListAsync();

            return View(usuarios);
        }
        //Carrega a tela de perfil

        [HttpGet]
        public async Task<IActionResult> Perfil(int id)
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

            // //Carrega as musicas Disponiveis




            return View("Perfil");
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
                .Include(u => u.Id_ArtistaNavigation)
                .ToListAsync()
            };


            return View("ListarMusica", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ListarMusica(ListarMusicaViewModels model)
        {

            // var musica = await _context.Musica.FirstAsync(u => u.Id_Musica == model.Id_Musica);
            // var artista = await _context.Musica.FirstAsync(u => u.Id_Artista == model.Id_Artista);
            // var genero = await _context.Musica.FirstAsync(u => u.Id_Genero == model.Id_Genero);



            // return View(model);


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



