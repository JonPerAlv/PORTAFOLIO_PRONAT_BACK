using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheTipoRegistroDTO
{
    public long iIdInstrumentoLecheTipoRegistro { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdTipoRegistro { get; set; }

    /*
    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoRegistroDTO iIdTipoRegistroNavigation { get; set; } = null!;
    */
}
