using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrMielApisTratFueraDTO
{
    public long iIdInstMielApisFueraCaja { get; set; }

    public long iIdInstrumentoMielApis { get; set; }

    public int iIdTratamientoFuera { get; set; }

    /*
    public virtual PRONAT_InstrumentoMiel_Apis iIdInstrumentoMielApisNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatTratamientosFuera iIdTratamientoFueraNavigation { get; set; } = null!;
    */
}
