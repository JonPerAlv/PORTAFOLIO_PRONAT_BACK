using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheEnfermedadTrastornoDTO
{
    public long iIdInstrumentoLecheEnfermedadTrastorno { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdEnfermedadTrastorno { get; set; }

    /*
    public virtual PRONAT_CatEnfermedadTrastornoDTO iIdEnfermedadTrastornoNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;
    */
}
