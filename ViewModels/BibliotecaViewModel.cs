
namespace Musichub_MVC.ViewModels
{
    public class BibliotecaViewModel
    {
        public List<MusicaBibliotecaViewModel> Musicas { get; set; } = new();

        public List<AlbumBibliotecaViewModel> Albuns { get; set; } = new();


        public int TotalMusicas => Musicas.Count;
        public int TotalAlbuns => Albuns.Count;
    }

    public class MusicaBibliotecaViewModel
    {
        public int IdMusica { get; set; }

        public string NomeMusica { get; set; } = string.Empty;

        public string NomeArtista { get; set; } = string.Empty;

        public string? NomeAlbum { get; set; }

        public string NomeGenero { get; set; } = string.Empty;

        public string? CapaMusica { get; set; }

        public string? ArquivoAudio { get; set; }
    }

    public class AlbumBibliotecaViewModel
    {
        public int IdAlbum { get; set; }

        public string NomeAlbum { get; set; } = string.Empty;

        public string NomeArtista { get; set; } = string.Empty;

        public string NomeGenero { get; set; } = string.Empty;

        public int TotalMusicas { get; set; }
    }
}
