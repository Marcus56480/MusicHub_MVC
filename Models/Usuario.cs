using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Usuario
{
    public int Id_Usuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public DateTime? DataCadastro { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool Excluido { get; set; } = false;

    public virtual ICollection<Administrador> Administrador { get; set; } = new List<Administrador>();

    public virtual ICollection<Artista> Artista { get; set; } = new List<Artista>();

    public virtual ICollection<Ouvinte> Ouvinte { get; set; } = new List<Ouvinte>();

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Musica> Id_Musica { get; set; } = new List<Musica>();
}
