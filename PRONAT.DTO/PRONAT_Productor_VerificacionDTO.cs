using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_Productor_VerificacionDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveProductor { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    //public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }
}
