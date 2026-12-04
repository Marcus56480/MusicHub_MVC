using System;
using System.Collections.Generic;

namespace Musichub_MVC.Models;

public partial class Administrador
{
    public int Id_Admin { get; set; }

    public string NIF { get; set; } = null!;

    public int Nivel_Acesso { get; set; }

    public int Id_Usuario { get; set; }

    public virtual Usuario Id_UsuarioNavigation { get; set; } = null!;
}
