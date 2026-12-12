﻿using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Musica
{
    public int Id_Musica { get; set; }

    public string NomeMusica { get; set; } = null!;

    public int Id_Artista { get; set; }

    public int Id_Genero { get; set; }

    public string Letra { get; set; } = null!;

    public string CapaMusica { get; set; } = null!;

    public string ArquivoAudio { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual Artista Id_ArtistaNavigation { get; set; } = null!;
    
    public virtual ICollection<Genero> Genero { get; set; } = null!;

    public virtual Genero Id_GeneroNavigation { get; set; } = null!;

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Usuario> Id_Usuario { get; set; } = new List<Usuario>();
}