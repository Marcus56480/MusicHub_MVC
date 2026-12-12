using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Playlist
{
    public int Id_Playlist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public int Id_Musica { get; set; }

    public int Id_Usuario { get; set; }

    public string? CaminhoImagem { get; set; }

    public virtual Musica Id_MusicaNavigation { get; set; } = null!;

    public virtual Usuario Id_UsuarioNavigation { get; set; } = null!;
}
