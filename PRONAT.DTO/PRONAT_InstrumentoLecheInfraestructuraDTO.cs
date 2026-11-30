using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheInfraestructuraDTO
{
    public long iIdInstrumentoLecheInfraestructura { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdInfraestructura { get; set; }

    /*
    public virtual PRONAT_CatInfraestructuraDTO iIdInfraestructuraNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;
    */
}
