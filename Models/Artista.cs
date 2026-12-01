using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Artista
{
    public int Id_Artista { get; set; }

    public int Id_Usuario { get; set; }

    public string NomeArtistico { get; set; } = null!;

    public int Id_Genero { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual Genero Id_GeneroNavigation { get; set; } = null!;

    public virtual Usuario Id_UsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
