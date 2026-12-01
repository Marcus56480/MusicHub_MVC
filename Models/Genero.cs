using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Genero
{
    public int Id_Genero { get; set; }

    public string Nome_Genero { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<Artista> Artista { get; set; } = new List<Artista>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
