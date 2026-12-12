namespace Musichub_MVC.Models
{
    // Um item da biblioteca (música, playlist, álbum, podcast, episódio...)
    public class ItemBiblioteca
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Sub { get; set; } = "";
        public string? Duracao { get; set; }
        public string Img { get; set; } = "";      // só o nome do arquivo, ex: "Carrossel1.Tim-maia.jpg"
        public string? Arquivo { get; set; }       // caminho do mp3, ex: "audio/tim-maia.mp3"
    }

    // Uma seção de carrossel (ex: "Tocadas recentemente")
    public class SecaoCarrossel
    {
        public string Titulo { get; set; } = "";
        public List<ItemBiblioteca> Itens { get; set; } = new();
    }

    // Tudo que a tela Biblioteca precisa
    public class BibliotecaViewModel
    {
        public List<SecaoCarrossel> Playlists { get; set; } = new();
        public List<SecaoCarrossel> Albuns { get; set; } = new();
        public List<SecaoCarrossel> Podcasts { get; set; } = new();
        public List<ItemBiblioteca> Musicas { get; set; } = new();
        public List<ItemBiblioteca> Episodios { get; set; } = new();
        public List<ItemBiblioteca> Downloads { get; set; } = new();
    }
}
