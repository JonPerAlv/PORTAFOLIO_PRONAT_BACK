using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoProgramacion
{
    public int iCveInstrumentoProgramacion { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public int? iAnio { get; set; }

    public int? iMes { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public int? iLimiteAsignaciones { get; set; }

    public DateTime? dFechaLimiteCaptura { get; set; }

    public virtual ICollection<PRONAT_InstrumentoAsignacion> PRONAT_InstrumentoAsignacion { get; set; } = new List<PRONAT_InstrumentoAsignacion>();

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
