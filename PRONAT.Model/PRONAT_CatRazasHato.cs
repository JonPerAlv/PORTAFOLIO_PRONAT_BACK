using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRazasHato
{
    public int iIdRazasHato { get; set; }

    public string cDescRazasHato { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
