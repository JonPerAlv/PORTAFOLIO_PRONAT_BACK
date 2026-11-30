using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_GastosEtapaFrijol
{
    public long iIdGastoEtapa { get; set; }

    public int iIdEtapa { get; set; }

    public long iIdInstrumento { get; set; }

    public double fGastoEtapa { get; set; }

    public virtual PRONAT_CatEtapaFrijol iIdEtapaNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoFrijol iIdInstrumentoNavigation { get; set; } = null!;
}
