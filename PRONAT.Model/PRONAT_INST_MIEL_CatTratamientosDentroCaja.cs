using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTratamientosDentroCaja
{
    public int iIdTratamientosDentro { get; set; }

    public string? cDescTratamientosDentro { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrMielMeliTratDentro> PRONAT_InstrMielMeliTratDentro { get; set; } = new List<PRONAT_InstrMielMeliTratDentro>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_Meliponina>();
}
