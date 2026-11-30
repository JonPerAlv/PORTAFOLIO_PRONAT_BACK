using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTratamientosFuera
{
    public int iIdTratamientosFuera { get; set; }

    public string? cDescTratamientosFuera { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrMielApisTratFuera> PRONAT_InstrMielApisTratFuera { get; set; } = new List<PRONAT_InstrMielApisTratFuera>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Apis> PRONAT_InstrumentoMiel_Apis { get; set; } = new List<PRONAT_InstrumentoMiel_Apis>();
}
