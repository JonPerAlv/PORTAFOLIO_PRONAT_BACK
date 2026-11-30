using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatMaterialAhumador
{
    public int iIdMaterial { get; set; }

    public string? cDescMaterial { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielApisMaterialAhumador> PRONAT_InstrumentoMielApisMaterialAhumador { get; set; } = new List<PRONAT_InstrumentoMielApisMaterialAhumador>();
}
