using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatSemilla
{
    public int iIdSemilla { get; set; }

    public string cDescSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
