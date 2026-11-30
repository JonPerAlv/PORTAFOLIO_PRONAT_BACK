using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_Productor_PredioDTO
{
    public int iCveRegistro { get; set; }

    public int? iCveProductor { get; set; }

    public int? iCvePredio { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    // public virtual PRONAT_PredioDTO iCvePredioNavigation { get; set; } = null!;

    // public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    // public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
