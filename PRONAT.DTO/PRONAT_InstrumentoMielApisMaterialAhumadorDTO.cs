using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoMielApisMaterialAhumadorDTO
{
    public long iIdInstrumentoMielApisMaterialAhumador { get; set; }

    public long iIdInstrumentoMielApis { get; set; }

    public int iIdMaterial { get; set; }

    //public virtual PRONAT_InstrumentoMiel_Apis iIdInstrumentoMielApisNavigation { get; set; } = null!;

    //public virtual PRONAT_INST_MIEL_CatMaterialAhumador iIdMaterialNavigation { get; set; } = null!;
}
