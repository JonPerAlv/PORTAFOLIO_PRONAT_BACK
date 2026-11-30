using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO
{
    public int iIdTratamientosDentro { get; set; }

    public string? cDescTratamientosDentro { get; set; }

    public bool? bActivo { get; set; }

    public List<PRONAT_InstrumentoMiel_MeliponinaDTO> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_MeliponinaDTO>();
}
