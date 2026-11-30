using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatSistemaPastoreo
{
    public int iIdSistemaPastoreo { get; set; }

    public string cDescSistemaPastoreo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
