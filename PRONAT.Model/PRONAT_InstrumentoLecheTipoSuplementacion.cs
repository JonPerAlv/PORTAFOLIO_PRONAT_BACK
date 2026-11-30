using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheTipoSuplementacion
{
    public long iIdInstrumentoLecheTipoSuplementacion { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdTipoSuplementacion { get; set; }

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoSuplementacion iIdTipoSuplementacionNavigation { get; set; } = null!;
}
