using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO
{
    public int iIdIncrementoColonia { get; set; }

    public string? cDescIncrementoColonia { get; set; }

    public bool? bActivo { get; set; }

    public List<PRONAT_InstrumentoMiel_MeliponinaDTO> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_MeliponinaDTO>();
}
