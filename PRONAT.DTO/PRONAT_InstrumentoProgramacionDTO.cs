using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoProgramacionDTO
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

    public virtual ICollection<PRONAT_InstrumentoAsignacionDTO> PRONAT_InstrumentoAsignacion { get; set; } = new List<PRONAT_InstrumentoAsignacionDTO>();

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
