using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Musichub_MVC.ViewModels
{
    public class CadastrarMusicaViewModel
    {


        [Required(ErrorMessage = "Informe o nome da música.")]
        [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
        public string NomeMusica { get; set; } = string.Empty;


        [Required(ErrorMessage = "Informe o artista.")]
        [StringLength(100, ErrorMessage = "O nome do artista pode ter no máximo 100 caracteres.")]
        public string Artista { get; set; } = string.Empty;


        [Required(ErrorMessage = "Informe o álbum.")]
        [StringLength(100, ErrorMessage = "O nome do álbum pode ter no máximo 100 caracteres.")]
        public string Album { get; set; } = string.Empty;


        [Required(ErrorMessage = "Informe a letra da música.")]
        [StringLength(8000, ErrorMessage = "A letra da música pode ter no máximo 8000 caracteres.")]
        public string Letra { get; set; } = string.Empty;


        [Required(ErrorMessage = "Informe pelo menos um gênero.")]
        [StringLength(100, ErrorMessage = "O gênero deve ter no máximo 100 caracteres.")]
        public string Id_Genero { get; set; } = string.Empty;
        public IFormFile? CapaMusica { get; set; }
    }
}

