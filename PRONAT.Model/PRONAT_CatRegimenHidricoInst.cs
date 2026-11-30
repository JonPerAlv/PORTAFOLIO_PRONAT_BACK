using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRegimenHidricoInst
{
    public int iIdRegimenHidricoInst { get; set; }

    public string cDescRegimenHidricoInst { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
