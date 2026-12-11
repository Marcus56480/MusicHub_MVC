using System.ComponentModel.DataAnnotations;

namespace Musichub_MVC.ViewModels
{
    // Reaproveita Nome, Email, Telefone, Senha e ConfirmarSenha do CadastroViewModel
    public class CadastroArtistaViewModel : CadastroViewModel
    {
        [Required(ErrorMessage = "Informe o nome do artista ou banda.")]
        [StringLength(100, ErrorMessage = "O nome do artista ou banda deve ter no máximo 100 caracteres.")]
        public string NomeArtistico { get; set; } = string.Empty;
    }
}