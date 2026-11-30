using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatOtrosIngresos
{
    public int iIdOtrosIngresos { get; set; }

    public string cDescOtrosIngresos { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
