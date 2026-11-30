using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatIdentificacionAnimales
{
    public int iIdIdentificacionAnimales { get; set; }

    public string cDescIdentificacionAnimales { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
