using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLechePracticaOrdenaDTO
{
    public long iIdInstrumentoLechePracticaOrdena { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdPracticaOrdena { get; set; }

    /*
    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatPracticaOrdenaDTO iIdPracticaOrdenaNavigation { get; set; } = null!;
    */
}
