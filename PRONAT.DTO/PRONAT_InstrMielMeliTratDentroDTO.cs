using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrMielMeliTratDentroDTO
{
    public long iIdInstMielMeliDentroCaja { get; set; }

    public long iIdInstrumentoMielMeli { get; set; }

    public int iIdTratamientoDentro { get; set; }

    /*
    public virtual PRONAT_InstrumentoMiel_Meliponina iIdInstrumentoMielMeliNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatTratamientosDentroCaja iIdTratamientoDentroNavigation { get; set; } = null!;
    */
}
