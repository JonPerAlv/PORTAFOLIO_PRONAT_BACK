using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCicloAgricola
{
    public int iIdCicloAgricola { get; set; }

    public string cDescCicloAgricola { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
