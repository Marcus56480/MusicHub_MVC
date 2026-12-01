using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Album
{
    public int Id_Album { get; set; }

    public string NomeAlbum { get; set; } = null!;

    public int Id_Artista { get; set; }

    public int Id_Musica { get; set; }

    public int Id_Genero { get; set; }

    public virtual Artista Id_ArtistaNavigation { get; set; } = null!;

    public virtual Genero Id_GeneroNavigation { get; set; } = null!;

    public virtual Musica Id_MusicaNavigation { get; set; } = null!;
}
