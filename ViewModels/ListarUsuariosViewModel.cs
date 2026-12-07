using Musichub_MVC.Models;

namespace Musichub_MVC.ViewModels;

public class ListarUsuariosViewModel
{
    public List<Usuario> Usuarios { get; set; } = new();

    // Filtros (mantidos entre as páginas)
    public string? Busca { get; set; }
    public string? TipoUsuario { get; set; }

    // Paginação
    public int PaginaAtual { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 5;
    public int TotalUsuarios { get; set; }

    public int TotalPaginas =>
        (int)Math.Ceiling(TotalUsuarios / (double)TamanhoPagina);
}