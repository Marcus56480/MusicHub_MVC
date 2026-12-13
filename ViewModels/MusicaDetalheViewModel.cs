namespace Musichub_MVC.Models
{
    // Item da lista "Mais do Artista"
    public class MusicaRelacionada
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
    }

    // Tudo que a tela da música precisa
    public class MusicaDetalheViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Artista { get; set; } = "";
        public string Capa { get; set; } = "";         
        public string? Playlist { get; set; }           
        public string? Letra { get; set; }            
        public string? Ano { get; set; }                
        public string Compositor { get; set; } = "";    
        public List<MusicaRelacionada> MaisDoArtista { get; set; } = new();
    }
}
