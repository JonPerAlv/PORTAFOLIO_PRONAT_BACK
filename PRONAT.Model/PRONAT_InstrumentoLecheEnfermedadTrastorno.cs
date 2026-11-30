using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheEnfermedadTrastorno
{
    public long iIdInstrumentoLecheEnfermedadTrastorno { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdEnfermedadTrastorno { get; set; }

    public virtual PRONAT_CatEnfermedadTrastorno iIdEnfermedadTrastornoNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;
}
