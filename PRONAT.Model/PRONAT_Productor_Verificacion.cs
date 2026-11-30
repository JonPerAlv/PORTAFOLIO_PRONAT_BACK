using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Productor_Verificacion
{
    public int iCveRegistro { get; set; }

    public int iCveProductor { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual PRONAT_Productor iCveProductorNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }
}
