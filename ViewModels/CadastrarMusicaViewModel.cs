using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Musichub_MVC.ViewModels
{
    public class CadastrarMusicaViewModel
    {
        public const int MaxGeneros = 3;

        [Required(ErrorMessage = "Informe o nome da música.")]
        [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
        public string NomeMusica { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o nome do artista.")]
        [StringLength(100, ErrorMessage = "O nome do artista pode ter no máximo 100 caracteres.")]
        public string NomeArtista { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o álbum.")]
        [StringLength(100, ErrorMessage = "O nome do álbum pode ter no máximo 100 caracteres.")]
        public string Album { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a letra da música.")]
        [StringLength(8000, ErrorMessage = "A letra da música pode ter no máximo 8000 caracteres.")]
        public string Letra { get; set; } = string.Empty;
        public IFormFile? CapaMusica { get; set; }

        public IFormFile? ArquivoAudio { get; set; }

        [BindNever]
        [ValidateNever]
        public List<string> ArtistasSugeridos { get; set; } = new();


        [Required(ErrorMessage = "Informe o gênero da música.")]
        public string genero { get; set; } = string.Empty;

    }
}
