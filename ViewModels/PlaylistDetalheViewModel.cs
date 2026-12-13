namespace Musichub_MVC.Models
{
    // Uma música dentro da tela de playlist
    public class FaixaPlaylist
    {
        public int Numero { get; set; }
        public int IdMusica { get; set; }
        public string Titulo { get; set; } = "";
        public string Artista { get; set; } = "";
        public string Genero { get; set; } = "";
        public string Duracao { get; set; } = "—";   
    }


    public class PlaylistDetalheViewModel
    {
        public string Nome { get; set; } = "";
        public string Capa { get; set; } = "";
        public int TotalMusicas => Musicas.Count;
        public List<FaixaPlaylist> Musicas { get; set; } = new();
    }
}
