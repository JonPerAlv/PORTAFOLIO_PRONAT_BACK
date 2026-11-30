using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrMielApisTratDentroDTO
{
    public long iIdInstMielApisDentroCaja { get; set; }

    public long iIdInstrumentoMielApis { get; set; }

    public int iIdTratamientoDentro { get; set; }

    /*
    public virtual PRONAT_InstrumentoMiel_Apis iIdInstrumentoMielApisNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatTratamientosDentro iIdTratamientoDentroNavigation { get; set; } = null!;
    */
}
