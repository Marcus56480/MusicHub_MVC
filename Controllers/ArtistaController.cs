using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Data;
using Musichub_MVC.ViewModels;

public class ArtistaController : Controller
{
    private readonly AppDbContext _context;

    public ArtistaController(AppDbContext context)
    {
        _context = context;
    }

[HttpGet]
public async Task<IActionResult> Perfil(int id)
{
    var artista = await _context.Artista
        .Include(a => a.Id_UsuarioNavigation)
        .Include(a => a.Id_GeneroNavigation)
        .Include(a => a.Album)
        .FirstOrDefaultAsync(a => a.Id_Artista == id);

    if (artista == null)
        return NotFound();

    var viewModel = new PerfilArtistaViewModel
    {
        Id_Artista = artista.Id_Artista,
        NomeArtistico = artista.NomeArtistico,
        NomeUsuario = artista.Id_UsuarioNavigation.Nome,
        CaminhoFoto = artista.Id_UsuarioNavigation.CaminhoFoto,
        NomeGenero = artista.Id_GeneroNavigation.Nome_Genero,
        Albuns = artista.Album.ToList()
    };

    return View(viewModel);
}
}