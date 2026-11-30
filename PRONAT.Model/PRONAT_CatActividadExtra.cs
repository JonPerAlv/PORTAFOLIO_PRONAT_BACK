using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatActividadExtra
{
    public int iIdActividadExtra { get; set; }

    public string cDescActividadExtra { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
