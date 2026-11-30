using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLechePracticaOrdena
{
    public long iIdInstrumentoLechePracticaOrdena { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdPracticaOrdena { get; set; }

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatPracticaOrdena iIdPracticaOrdenaNavigation { get; set; } = null!;
}
