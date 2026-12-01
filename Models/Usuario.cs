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

    public virtual ICollection<Adm> Adm { get; set; } = new List<Adm>();

    public virtual ICollection<Artista> Artista { get; set; } = new List<Artista>();

    public virtual ICollection<Ouvinte> Ouvinte { get; set; } = new List<Ouvinte>();
}
