using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatClima
{
    public int iIdClima { get; set; }

    public string cDescClima { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
