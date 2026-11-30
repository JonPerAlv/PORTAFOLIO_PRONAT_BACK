using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Tecnico_EntidadesMunicipiosSecundarios
{
    public int iCveRegistro { get; set; }

    public int iCveTecnico { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    public bool bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
