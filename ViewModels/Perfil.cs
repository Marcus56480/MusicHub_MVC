using System.ComponentModel.DataAnnotations;

namespace Musichub_MVC.ViewModels;


public class Perfil
{
    public int Id_Usuario { get; set; }

    [Required(ErrorMessage = "Informe o nome completo.")]
 
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [MinLength(6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
    public string? Senha { get; set; }

    [StringLength(20)]
    public string? Celular { get; set; }

    public string? CaminhoFoto { get; set; }

    public IFormFile? Foto { get; set; }
    
}