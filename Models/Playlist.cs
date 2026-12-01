using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Playlist
{
    public int Id_Playlist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public int Id_Musica { get; set; }

    public virtual Musica Id_MusicaNavigation { get; set; } = null!;
}
