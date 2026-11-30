using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheTipoRegistro
{
    public long iIdInstrumentoLecheTipoRegistro { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdTipoRegistro { get; set; }

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoRegistro iIdTipoRegistroNavigation { get; set; } = null!;
}
