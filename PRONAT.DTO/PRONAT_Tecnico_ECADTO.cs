using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_Tecnico_ECADTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveECA { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    //public virtual PRONAT_ECA iCveECANavigation { get; set; } = null!;

    //public virtual PRONAT_Tecnico iCveTecnicoNavigation { get; set; } = null!;

    //public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    //public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
