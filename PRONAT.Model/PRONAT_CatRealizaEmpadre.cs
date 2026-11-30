using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRealizaEmpadre
{
    public int iIdRealizaEmpadre { get; set; }

    public string cDescRealizaEmpadre { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
