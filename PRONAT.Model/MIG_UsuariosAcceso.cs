using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_UsuariosAcceso
{
    public int iCveRegistro { get; set; }

    public int iCveUsuario { get; set; }

    public DateTime? dFechaUltimoAcceso { get; set; }

    public virtual MIG_Usuarios iCveUsuarioNavigation { get; set; } = null!;
}
