using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class v_Rep_Tecnico
{
    public int TecID { get; set; }

    public int? Region { get; set; }

    public int? EntID { get; set; }

    public string? EntTrabajoDesc { get; set; }

    public int? MunID { get; set; }

    public string? MunTrabajoDesc { get; set; }

    public string? Localidad { get; set; }

    public int? CultSysID { get; set; }

    public string? CultSysDesc { get; set; }

    public int? CargoID { get; set; }

    public string? CargoDesc { get; set; }

    public int? PerfilID { get; set; }

    public string? PerfilDesc { get; set; }

    public string? Apellido1 { get; set; }

    public string? Apellido2 { get; set; }

    public string? Nombre { get; set; }

    public string? CURP { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? EstatusID { get; set; }

    public string? EstatusDesc { get; set; }

    public int? LenguaID { get; set; }

    public string? LenguaDesc { get; set; }

    public int? GrupoID { get; set; }

    public string? GrupoDesc { get; set; }

    public int? EntParticularID { get; set; }

    public string? EntParticularDesc { get; set; }

    public int? MunParticularID { get; set; }

    public string? MunParticularDesc { get; set; }

    public string CveECA_Literal { get; set; } = null!;

    public string NombreECA_Literal { get; set; } = null!;
}
