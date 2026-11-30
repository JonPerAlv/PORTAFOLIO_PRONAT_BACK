using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheCausaDesechoDTO
{
    public long iIdInstrumentoLecheCausaDesecho { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdCausaDesecho { get; set; }

    /*
    public virtual PRONAT_CatCausaDesechoDTO iIdCausaDesechoNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;
    */
}
