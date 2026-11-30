using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Tecnico_Verificacion
{
    public int iCveRegistro { get; set; }

    public int iCveTecnico { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual PRONAT_Tecnico iCveTecnicoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }
}
