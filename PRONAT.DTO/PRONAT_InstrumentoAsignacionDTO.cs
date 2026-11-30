using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoAsignacionDTO
{
    public long iCveInstrumentoAsignacion { get; set; }

    public int iCveProductor { get; set; }

    public int iCveInstrumentoProgramacion { get; set; }

    public long iIdInstrumento { get; set; }

    public int iCveTecnicoSnapshot { get; set; }

    public int iCveEcaSnapshot { get; set; }

    public int iCvePredioSnapshot { get; set; }

    public bool? bActivo { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public int iCveCatEstatusAsignacion { get; set; }

    public string? cMotivoCancelacion { get; set; }

    public virtual PRONAT_InstrumentoProgramacionDTO iCveInstrumentoProgramacionNavigation { get; set; } = null!;

    public virtual PRONAT_ProductorDTO iCveProductorNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO iCveUsuarioRegistroNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
