using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatBioinsumos
{
    public int iIdBioinsumos { get; set; }

    public string cDescBioinsumos { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
