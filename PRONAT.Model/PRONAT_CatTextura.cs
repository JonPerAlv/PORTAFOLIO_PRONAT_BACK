using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTextura
{
    public int iIdTextura { get; set; }

    public string cDescTextura { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
