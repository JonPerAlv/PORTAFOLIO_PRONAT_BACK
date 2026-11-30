using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTratamientosDentro
{
    public int iIdTratamientosDentro { get; set; }

    public string? cDescTratamientosDentro { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrMielApisTratDentro> PRONAT_InstrMielApisTratDentro { get; set; } = new List<PRONAT_InstrMielApisTratDentro>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Apis> PRONAT_InstrumentoMiel_Apis { get; set; } = new List<PRONAT_InstrumentoMiel_Apis>();
}
