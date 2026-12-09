using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.Timeouts;

namespace Musichub_MVC.ViewModels;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    public string Nome { get; set; } = string.Empty; 

    [Required(ErrorMessage = "O E-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Informe um E-mail Válido")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O numero de telefone é obrigatório")]
    [StringLength(20)]
    public string Telefone { get; set; } = string.Empty;

    public DateOnly DataNascimento { get; set; }

    public string TipoUsuario { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string? NIF { get; set; }

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Informe a senha")]
    [MinLength (6, ErrorMessage = "A senha deve conter pelo menos 6 caracteres.")]
    public string senha { get; set; } = string.Empty;

    public string? NomeArtistico { get; set; }

    [Compare(nameof(senha), ErrorMessage = "As senhas não conferem.")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    public int? Id_Genero { get; set; }
}