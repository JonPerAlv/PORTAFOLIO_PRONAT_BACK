using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class Resp_RolOperacion_JPA
{
    public string? cRuta { get; set; }

    public int iCveRolOperacion { get; set; }

    public int iCveRol { get; set; }

    public int iCvePagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }
}
