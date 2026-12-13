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

            };

            return View(vm);
        }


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
                    IdMusica = p.Id_Musica,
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
                        IdMusica = l.IdMusica,
                        Titulo = l.Titulo,
                        Artista = l.Artista ?? "Artista desconhecido",
                        Genero = l.Genero
                    })
                    .ToList()
            };

            return View(vm);
        }
        public async Task<IActionResult> Musica(int id, string? playlist)
        {
            var musica = await _context.Musica
                .Where(m => m.Id_Musica == id)
                .Select(m => new
                {
                    m.NomeMusica,
                    m.Letra,
                    m.Id_Artista,
                    Artista = m.Id_ArtistaNavigation.NomeArtistico
                })
                .FirstOrDefaultAsync();

            if (musica == null) return NotFound();

            string capa = ImgPadrao;
            if (!string.IsNullOrWhiteSpace(playlist))
            {
                int idUsuario = ObterIdUsuario();

                var imgPlaylist = await _context.Playlist
                    .Where(p => p.NomePlaylist == playlist
                             && p.Id_Usuario == idUsuario
                             && p.CaminhoImagem != null
                             && p.CaminhoImagem != "")
                    .Select(p => p.CaminhoImagem)
                    .FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(imgPlaylist)) capa = imgPlaylist;
            }

            var maisDoArtista = await _context.Musica
                .Where(m => m.Id_Artista == musica.Id_Artista && m.Id_Musica != id)
                .OrderBy(m => m.NomeMusica)
                .Take(4)
                .Select(m => new MusicaRelacionada { Id = m.Id_Musica, Nome = m.NomeMusica })
                .ToListAsync();

            var vm = new MusicaDetalheViewModel
            {
                Id = id,
                Nome = musica.NomeMusica,
                Artista = musica.Artista ?? "Artista desconhecido",
                Capa = capa,
                Playlist = playlist,
                Compositor = musica.Artista ?? "Artista desconhecido",
                Letra = musica.Letra,
                MaisDoArtista = maisDoArtista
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
