using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina
{
    public int iIdIncrementoColonia { get; set; }

    public string? cDescIncrementoColonia { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_Meliponina>();
}
