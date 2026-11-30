using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheInfraestructura
{
    public long iIdInstrumentoLecheInfraestructura { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdInfraestructura { get; set; }

    public virtual PRONAT_CatInfraestructura iIdInfraestructuraNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;
}
