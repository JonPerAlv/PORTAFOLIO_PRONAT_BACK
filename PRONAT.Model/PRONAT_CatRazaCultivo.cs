using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRazaCultivo
{
    public int iIdRazaCultivo { get; set; }

    public string cDescRazaCultivo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
