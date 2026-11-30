using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTratamientosFueraCaja
{
    public int iIdTratamientosFuera { get; set; }

    public string? cDescTratamientosFuera { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrMielMeliTratFuera> PRONAT_InstrMielMeliTratFuera { get; set; } = new List<PRONAT_InstrMielMeliTratFuera>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_Meliponina>();
}
