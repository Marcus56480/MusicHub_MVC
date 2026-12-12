using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Data;
using Musichub_MVC.Models;

namespace Musichub_MVC.Controllers
{
    public class BibliotecaController : Controller
    {
        private readonly AppDbContext _context;

        // Imagem usada quando o artista não tem foto cadastrada (nome do arquivo em wwwroot/imgs/imagens. biblioteca/)
        private const string ImgPadrao = "Carrossel.Vertical.jpg";

        public BibliotecaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Biblioteca()
        {
            int idUsuario = ObterIdUsuario();

            var vm = new BibliotecaViewModel
            {
                // ---------- PLAYLISTS do usuário (agrupadas pelo nome) ----------
                Playlists = new List<SecaoCarrossel>
                {
                    new SecaoCarrossel
                    {
                        Titulo = "Suas playlists",
                        Itens = await ObterPlaylists(idUsuario)
                    }
                },

                // ---------- ÁLBUNS (agrupados pelo nome + artista) ----------
                Albuns = new List<SecaoCarrossel>
                {
                    new SecaoCarrossel
                    {
                        Titulo = "Seus álbuns",
                        Itens = await ObterAlbuns()
                    }
                },

                // ---------- MÚSICAS (as favoritas do usuário) ----------
                Musicas = await ObterMusicas(idUsuario)

                // Podcasts, Episodios e Downloads ainda não têm tabela no banco,
                // por isso ficam vazios (a tela mostra "Nada por aqui ainda.").
            };

            return View(vm);
        }

        // Tela de detalhe: /Biblioteca/Playlist?nome=Rock Brasileiro
        public async Task<IActionResult> Playlist(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return NotFound();

            int idUsuario = ObterIdUsuario();

            var linhas = await _context.Playlist
                .Where(p => p.NomePlaylist == nome && p.Id_Usuario == idUsuario)
                .OrderBy(p => p.Id_Playlist)
                .Select(p => new
                {
                    p.CaminhoImagem,
                    Titulo = p.Id_MusicaNavigation.NomeMusica,
                    Artista = p.Id_MusicaNavigation.Id_ArtistaNavigation.NomeArtistico,
                    Genero = p.Id_MusicaNavigation.Id_GeneroNavigation.Nome_Genero
                })
                .ToListAsync();

            if (!linhas.Any()) return NotFound();

            var vm = new PlaylistDetalheViewModel
            {
                Nome = nome,
                Capa = linhas.Select(l => l.CaminhoImagem).FirstOrDefault(c => !string.IsNullOrEmpty(c)) ?? ImgPadrao,
                Musicas = linhas
                    .Select((l, i) => new FaixaPlaylist
                    {
                        Numero = i + 1,
                        Titulo = l.Titulo,
                        Artista = l.Artista ?? "Artista desconhecido",
                        Genero = l.Genero
                    })
                    .ToList()
            };

            return View(vm);
        }

        private async Task<List<ItemBiblioteca>> ObterPlaylists(int idUsuario)
        {
            var linhas = await _context.Playlist
                .Where(p => p.Id_Usuario == idUsuario)
                .Select(p => new
                {
                    p.NomePlaylist,
                    Foto = p.CaminhoImagem
                })
                .ToListAsync();

            return linhas
                .GroupBy(l => l.NomePlaylist)
                .Select(g => new ItemBiblioteca
                {
                    Titulo = g.Key,
                    Sub = $"Playlist • {g.Count()} {(g.Count() == 1 ? "música" : "músicas")}",
                    Img = g.Select(x => x.Foto).FirstOrDefault(f => !string.IsNullOrEmpty(f)) ?? ImgPadrao
                })
                .ToList();
        }

        private async Task<List<ItemBiblioteca>> ObterAlbuns()
        {
            var linhas = await _context.Album
                .Select(a => new
                {
                    a.NomeAlbum,
                    Artista = a.Id_ArtistaNavigation.NomeArtistico,
                    Foto = a.Id_ArtistaNavigation.Id_UsuarioNavigation.CaminhoFoto
                })
                .ToListAsync();

            return linhas
                .GroupBy(l => new { l.NomeAlbum, l.Artista })
                .Select(g => new ItemBiblioteca
                {
                    Titulo = g.Key.NomeAlbum,
                    Sub = $"{g.Key.Artista ?? "Artista desconhecido"} • {g.Count()} {(g.Count() == 1 ? "faixa" : "faixas")}",
                    Img = g.Select(x => x.Foto).FirstOrDefault(f => !string.IsNullOrEmpty(f)) ?? ImgPadrao
                })
                .ToList();
        }

        private async Task<List<ItemBiblioteca>> ObterMusicas(int idUsuario)
        {
            var musicas = await _context.Usuario
                .Where(u => u.Id_Usuario == idUsuario)
                .SelectMany(u => u.Id_Musica)
                .Select(m => new
                {
                    m.Id_Musica,
                    m.NomeMusica,
                    Artista = m.Id_ArtistaNavigation.NomeArtistico,
                    Foto = m.Id_ArtistaNavigation.Id_UsuarioNavigation.CaminhoFoto
                })
                .ToListAsync();

            return musicas
                .Select(m => new ItemBiblioteca
                {
                    Id = m.Id_Musica,
                    Titulo = m.NomeMusica,
                    Sub = m.Artista ?? "Artista desconhecido",
                    Img = !string.IsNullOrEmpty(m.Foto) ? m.Foto : ImgPadrao
                })
                .ToList();
        }

    
        private int ObterIdUsuario()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : 0;

        }
    }
}
