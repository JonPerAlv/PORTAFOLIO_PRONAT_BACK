using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheCausaDesecho
{
    public long iIdInstrumentoLecheCausaDesecho { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdCausaDesecho { get; set; }

    public virtual PRONAT_CatCausaDesecho iIdCausaDesechoNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;
}
