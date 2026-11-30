using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class V_ReporteGeneralInstrumentosDTO
{
    public long iCveInstrumentoAsignacion { get; set; }

    public int iCveProductor { get; set; }

    public string? cCURP { get; set; }

    public string? cNombreCompleto { get; set; }

    public string? cCorreo { get; set; }

    public string? cTelefono { get; set; }

    public string? cEstado { get; set; }

    public string? cMunicipio { get; set; }

    public string? cNombreTecnico { get; set; }

    public string? cNombreECA { get; set; }

    public int iCveInstrumentoProgramacion { get; set; }

    public string? cDescCategoriaCultivo { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public int? iAnio { get; set; }

    public int? iMes { get; set; }

    public long iIdInstrumento { get; set; }

    public DateTime dFechaAsignacion { get; set; }

    public string? cLocalidad_Comunidad { get; set; }

    public double? fSuperficie { get; set; }

    public int? iNumColmenas { get; set; }

    public int? iNumeroCabezasGanado { get; set; }

    public string cEstatus { get; set; } = null!;
}
