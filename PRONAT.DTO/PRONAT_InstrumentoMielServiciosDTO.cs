using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoMielServiciosDTO
{
    public long iIdInstrumentoMielServicio { get; set; }

    public long iIdInstrumentoMiel { get; set; }

    public int iIdServicio { get; set; }

    //public virtual PRONAT_InstrumentoMiel iIdInstrumentoMielNavigation { get; set; } = null!;

    //public virtual PRONAT_INST_MIEL_CatServicios? iIdServicioNavigation { get; set; }
}
