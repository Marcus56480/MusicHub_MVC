using Musichub_MVC.Models;

namespace Musichub_MVC.ViewModels
{
    public class PerfilArtistaViewModel
    {
        public int Id_Artista { get; set; }

        public string? NomeArtistico { get; set; }

        public string NomeUsuario { get; set; } = null!;

        public string? CaminhoFoto { get; set; }

        public string NomeGenero { get; set; } = null!;

        public List<Album> Albuns { get; set; } = new();
    }
}