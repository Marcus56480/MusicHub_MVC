using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Ouvinte
{
    public int Id_Ouvinte { get; set; }

    public int Id_Usuario { get; set; }

    public virtual Usuario Id_UsuarioNavigation { get; set; } = null!;
}
