using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Musichub_MVC.ViewModels;

public class EditarUsuarioViewModel
{
    public int Id_Usuario { get; set; }

    [Required(ErrorMessage = "Informe seu nome completo.")]
    [StringLength(50)]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Informe seu telefone.")]
    [StringLength(20)]
    public string Telefone { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public IFormFile? Foto { get; set; }

    // Opcional: só altera a senha se for preenchida
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "A senha deve conter pelo menos 6 caracteres.")]
    public string? Senha { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não coincidem.")]
    public string? ConfirmarSenha { get; set; }
}