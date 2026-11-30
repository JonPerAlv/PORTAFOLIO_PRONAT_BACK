using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_ECA_PRODUCTORDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveECA { get; set; }

    public int? iCveProductor { get; set; }

    public DateTime? dFechaInicioParticipacion { get; set; }

    public DateTime? dFechaBajaParticipacion { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }


}
