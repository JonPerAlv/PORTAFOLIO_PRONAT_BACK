using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrMielMeliTratFuera
{
    public long iIdInstMielMeliFueraCaja { get; set; }

    public long iIdInstrumentoMielMeli { get; set; }

    public int iIdTratamientoFuera { get; set; }

    public virtual PRONAT_InstrumentoMiel_Meliponina iIdInstrumentoMielMeliNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatTratamientosFueraCaja iIdTratamientoFueraNavigation { get; set; } = null!;
}
