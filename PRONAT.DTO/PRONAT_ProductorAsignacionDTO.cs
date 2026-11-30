using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_ProductorAsignacionDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveProductor { get; set; }

    public int? iCveCicloAsignacion { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    // public virtual PRONAT_CatCicloAsignacion iCveCicloAsignacionNavigation { get; set; } = null!;
}
