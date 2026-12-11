
using System.ComponentModel.DataAnnotations;
using Musichub_MVC.Models;
namespace Musichub_MVC.ViewModels;

    public class ListarMusicaViewModels
    {
        
    public List<Musica> Musica { get; set; } = new List<Musica> ();

    // Filtros (mantidos entre as páginas)
    public string? Busca { get; set; }
    public string? TipoUsuario { get; set; }

    public bool? Excluido { get; set; }
    public int Id_Musica{get; set;}

    public int Id_Artista{get; set;}

    public int Id_Genero{get; set;}

        
    }




