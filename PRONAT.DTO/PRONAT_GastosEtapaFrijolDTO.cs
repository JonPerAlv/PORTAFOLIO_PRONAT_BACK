using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_GastosEtapaFrijolDTO
{
    public long iIdGastoEtapa { get; set; }

    public int iIdEtapa { get; set; }

    public long iIdInstrumento { get; set; }

    public double fGastoEtapa { get; set; }

    //public virtual PRONAT_CatEtapaFrijolDTO iIdEtapaNavigation { get; set; } = null!;

    //public virtual PRONAT_InstrumentoFrijolDTO iIdInstrumentoNavigation { get; set; } = null!;
}
