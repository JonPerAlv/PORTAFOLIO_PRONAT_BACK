using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheTipoSuplementacionDTO
{
    public long iIdInstrumentoLecheTipoSuplementacion { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdTipoSuplementacion { get; set; }

    /*
    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoSuplementacionDTO iIdTipoSuplementacionNavigation { get; set; } = null!;
    */
}
