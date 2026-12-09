using Musichub_MVC.Models;

namespace Musichub_MVC.ViewModels;

public class ListarUsuariosViewModel
{
    public List<Usuario> Usuarios { get; set; } = new();

    // Filtros (mantidos entre as páginas)
    public string? Busca { get; set; }
    public string? TipoUsuario { get; set; }

    public bool? Excluido { get; set; }
}