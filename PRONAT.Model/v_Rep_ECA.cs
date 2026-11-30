using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class v_Rep_ECA
{
    public string? CveECA { get; set; }

    public int? EntID { get; set; }

    public string? EntDesc { get; set; }

    public int? MunID { get; set; }

    public string? MunDesc { get; set; }

    public string? Localidad { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    public double? Superficie { get; set; }

    public double? TerritorioFuncional { get; set; }

    public bool? ProductorInovador { get; set; }

    public int? CultSysID { get; set; }

    public string? CultSysDesc { get; set; }

    public int? CicloID { get; set; }

    public string? CicloDesc { get; set; }

    public int? RegHidID { get; set; }

    public string? RegHidDesc { get; set; }

    public string? NombreECA { get; set; }

    public int? EstatusID { get; set; }

    public string? EstatusDesc { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string? MotivoBaja { get; set; }

    public string? DetalleBioInsumos { get; set; }

    public string? DetalleGermoplasma { get; set; }
}
