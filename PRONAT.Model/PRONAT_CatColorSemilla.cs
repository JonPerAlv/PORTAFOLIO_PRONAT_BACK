using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatColorSemilla
{
    public int iIdColorSemilla { get; set; }

    public string cDescColorSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
